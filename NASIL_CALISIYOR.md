# BuildAndWar — Kodun Mantığı

Bu doküman `README.md`'nin ötesine geçip **sistemlerin neden bu şekilde tasarlandığını** anlatır. Amaç, projeye yeni katılan birinin "bu kod ne yapıyor" değil "bu kod neden böyle" sorusuna cevap bulabilmesi.

## 1. Genel katman yapısı

```
Assets/Scripts/
  Core/         Grid, occupancy, singleton altyapısı, oyunun tek giriş noktası (GameManager)
  Data/         ScriptableObject tanımları (bina/birim istatistikleri, tasarımcı verisi)
  Buildings/    Bina hiyerarşisi
  Units/        Birim hiyerarşisi
  Movement/     Birimlerin grid üzerinde fiziksel hareketi
  Pathfinding/  A* algoritması (grid'den ve birimlerden bağımsız, saf algoritma)
  Combat/       Can, mermi, patlama efektleri
  Production/   Factory + object pool
  Placement/    Bina yerleştirme akışı
  Selection/    Seçim ve sağ-tık komutları
  UI/           Controller/View ayrımı + sonsuz kaydırma
```

Bağımlılık yönü genelde yukarıdan aşağıya tek yönlüdür: `Units`/`Buildings`, `Movement` ve `Pathfinding`'i kullanır; `Pathfinding` hiçbir üst katmanı bilmez, sadece `GridManager`/`GridOccupancyMap` üzerinden çalışır. Bu sayede A* algoritması bağımsız test edilebilir (`AStarPathfinderTests.cs`).

## 2. Grid sistemi: koordinat dönüşümleri ve "işgal" (occupancy)

`GridManager` (`Core/GridManager.cs`) grid'in **geometrisini** tutar: `width`, `height`, `cellSize`, `originPosition`. İki temel dönüşüm fonksiyonu var:

- `WorldToCell(Vector3)` → dünya koordinatını hücre indeksine çevirir (`Mathf.FloorToInt`).
- `CellToWorldCenter(Vector2Int)` → bir hücrenin **merkezinin** dünya koordinatını verir (`+0.5f` ofseti bu yüzden var).

Bu ikisi arasında gidip gelmek projedeki hemen her sistemin (hareket, yerleştirme, spawn) temelini oluşturuyor.

`GridOccupancyMap` (`Core/GridOccupancyMap.cs`) ise **hangi hücrenin dolu olduğunu** tutan ayrı bir yapı — `GridManager`'ın kendisi değil, `Occupancy` property'si üzerinden erişilen bir `Dictionary<Vector2Int, OccupantKind>`. Neden ayrı bir sınıf: grid geometrisi ile "kim nerede duruyor" bilgisi farklı yaşam döngülerine sahip (geometri sahne boyunca sabit, doluluk sürekli değişiyor).

**`OccupantKind` ayrımı (Building/Unit) neden var?**
Başlangıçta tek bir `HashSet<Vector2Int>` vardı (sadece dolu/boş). Sorun: birimler biraz büyüdüğünde (1 hücreden büyük collider), pathfinding "clearance ring" (bkz. bölüm 4) hem binalara hem diğer birimlere karşı boşluk istiyordu — bu da bir Barracks'ın çıkışına yakın kümelenen birkaç askerin **birbirini kalıcı olarak kilitlemesine** yol açıyordu (hiçbir hücre tüm komşulardan yeterince uzak değildi). Çözüm: `OccupantKind` ile "bu hücrede bina mı birim mi var" ayrımı yapılıyor; pathfinding'in geniş temizlik halkası (clearance ring) **sadece binalara** bakıyor, tam hücre kontrolü ise hâlâ herkese karşı geçerli (`AStarPathfinder.IsWalkable`, satır ~130-155). Böylece birimler birbirine yol bulmada engel olmuyor ama yine de üst üste binemiyorlar (buna fiziksel çarpışmayı zaten Box2D collider'lar engelliyor).

## 3. Varlık modeli: `SelectableDamageableEntity`

`Building` ve `Unit`'in ortak bir atası var: `SelectableDamageableEntity` (`Core/SelectableDamageableEntity.cs`). Bunun sebebi: seçilebilme, hasar alma, ölüm, hit-flash (kırmızı yanıp sönme) ve Y-eksenine göre sıralama (`sortingOrder`) davranışları her ikisinde de birebir aynı — sadece "veri kaynağı" (bina verisi mi birim verisi mi) farklı.

- `Health` (`Combat/Health.cs`) can mantığını taşıyan **ayrı, MonoBehaviour olmayan** bir sınıf. `SelectableDamageableEntity` bunu sarmalayıp (`IDamageable` arayüzü üzerinden) dışa event olarak sunuyor (`OnHealthChanged`, `OnDeath`). Can mantığının Unity'den bağımsız, saf bir C# sınıfı olması `HealthTests.cs`'in Unity çalıştırmadan (yani `[Test]`, `[UnityTest]` değil) test edilebilmesini sağlıyor.
- `RefreshSortingOrder()` her ikisi için de var ama farklı sıklıkta çağrılıyor: `Building` sadece `Initialize`'da bir kez (bina hareket etmiyor), `Unit` ise her `LateUpdate`'te (birim sürekli hareket ediyor, ekran derinliği sürekli değişmeli). Bunun sebebi: birimin görsel sprite'ı (`VisualSize`) collider'ından bilerek daha büyük tutuluyor (aşağıda bölüm 5), bu yüzden yakın duran birim/binaların sanatı ekranda üst üste biniyor — sürekli Y-sıralama bu binişmeyi "derinlik" gibi gösteriyor, hatalı render gibi değil.

## 4. Üretim ve spawn: `EntityFactory`

`EntityFactory` (`Production/EntityFactory.cs`) hem bina hem birim üretiminin **tek girişi**. İki fonksiyonu var:

- `CreateBuilding`: doğrudan verilen `originCell`'e yerleştirir (yerleştirme geçerliliği zaten `BuildingPlacementController` tarafından önceden kontrol edildi).
- `CreateUnit`: **istenen** pozisyonu (barracks'ın spawn noktası) alır ama garanti olarak oraya koymaz — `TryFindFreeSpawnPosition` ile genişleyen halkalar halinde (`MinimumAlternateSpawnDistance = 2`'den başlayarak) en yakın boş alanı arar.

**Neden sabit spawn noktasına değil de arayarak yerleştiriyor?** Bir Barracks'tan art arda birkaç birim üretilirse (üretim anlık ve sınırsız — spec gereği), hepsi aynı noktada spawn olurdu ve Box2D collider'lar birbirini iterdi (asker "zıplayarak" geri sıçrıyormuş gibi görünüyordu). Bu yüzden spawn noktası sadece bir **tercih**, gerçek konum en yakın boş hücre.

**Neden arama 1 hücre değil 2 hücreden başlıyor (`MinimumAlternateSpawnDistance`)?** Sabit spawn noktasının hemen 1 hücre komşusu genelde diğer üretilen birimlerle çakışıyordu; arama küçük bir yarıçapta kalınca büyük bir barракks'ın veya kümelenmiş askerlerin etrafında hep aynı dar bölgeye geri dönüyordu. 2'den başlamak bu darboğazı aşıyor.

**Footprint hesaplama:** `UnitFootprintCells` bir birimin **henüz hiç var olmayan** prefab'ının collider boyutunu okuyup (`BoxCollider2D.size * Unit.VisualScale`) kaç hücre kaplayacağını **spawn etmeden önce** hesaplıyor. Bu, `UnitMover.FootprintSizeCells`'in aynısını tekrar etmiş gibi görünse de bilerek ayrı: biri gerçek bir `GameObject` instance'ı üzerinde (`UnitMover`), diğeri henüz sahnede olmayan bir prefab asset'i üzerinde çalışıyor.

## 5. Hareket ve Pathfinding

### `Unit.VisualScale` vs `data.VisualSize`

Bu proje için önemli bir tasarım kararı: **görsel boyut ile fiziksel/pathfinding boyutu bilerek ayrılmış.** `Unit.Initialize` şunu yapıyor:

```csharp
transform.localScale = Vector3.one * VisualScale;      // 15x — collider'ı da büyütür
spriteRenderer.size = data.VisualSize / VisualScale;    // sprite'ı geri küçük local uzaya çevirip, sonra transform ile büyütür
```

Neden: bir askerin **görünmesi gereken boyut** ile **gerçekten kapladığı grid alanı** aynı olmak zorunda değil — asker sahnede net görünsün isteniyor ama pathfinding/çarpışma küçük kalsın isteniyor (aksi halde birimler birbirine çok erken engel olur). `BoxCollider2D` boyutu (`Soldier.prefab`) küçük kalıyor, `UnitData.visualSize` ise ekranda görünecek gerçek dünya boyutunu tanımlıyor.

### Occupancy + clearance mantığı (`UnitMover` + `AStarPathfinder`)

Bir birim hareket ederken iki ayrı "boşluk" kavramı var:

1. **Tam hücre kontrolü** (`IsCellOccupied`): hedef hücre kesinlikle boş olmalı, kim işgal ediyorsa etsin (bina ya da birim fark etmez).
2. **Clearance ring** (`clearance.x`, `clearance.y`): birimin collider'ı 1 hücreden büyükse, komşu hücrelerin de (yarıçap kadar) boş olması gerekiyor — ama **sadece binalara karşı** (bölüm 2'de anlatılan sebep).

`UnitMover.ClearanceCells` bunu `FootprintSizeCells / 2` olarak hesaplıyor; x ve y ayrı tutuluyor çünkü örneğin 3x4 hücrelik bir asker simetrik değil.

### Neden "kendi hücresini serbest bırakıp path bulup sonra tekrar işgal ediyor" (`FindPathIgnoringSelf`)

```csharp
ReleaseCell();
var path = AStarPathfinder.FindPath(...);
OccupyFootprint(start);
```

A* algoritması "başlangıç hücresi de dahil her yer boş olmalı" mantığıyla çalışıyor. Ama birimin **kendi** işgal ettiği hücre onun için "dolu" görünürse, hiçbir yol bulamaz (kendi ayağının dibinde takılı kalır). Bu yüzden path aranmadan hemen önce kendi hücresi serbest bırakılıyor, arama bitince hemen geri işgal ediliyor — bu iki satır arasında hiçbir `yield` yok, yani başka bir coroutine bu "açık pencereyi" göremiyor.

### Dinamik yeniden yol bulma (`FollowPathRoutine`)

Bir birim yürürken önüne engel çıkarsa (`IsPathClearIgnoringSelf` başarısız olursa), path baştan hesaplanıyor. Yeni path de bulunamazsa (tamamen kuşatılmışsa), `WaitForPathRoutine`'e devredip periyodik olarak (`RepathDelay = 0.2s`) tekrar deneniyor.

**Kritik detay — neden her retry'da mutlaka bir `yield` olmalı:** Bu projede gerçek bir Editor donması (freeze) yaşandı çünkü bir retry dalı `continue` ile döngü başına dönüp bir sonraki `yield`'e ulaşmadan tekrar aynı (deterministik) engellenmiş duruma düşüyordu — coroutine hiç durmadan CPU'yu tüketiyordu (tek thread'li Unity'de bu tüm Editor'ü kilitliyor, sadece oyunu değil). Kural: bir `while`/retry dalı içindeki **her** yol, en az bir `yield` içermeden bir sonraki iterasyona geçmemeli.

### Saldırı sırasında hareket (`Soldier.AttackRoutine` + `MoveTowardRange`)

Normal `MoveTo` hedef hücreye gider ama bir saldırı hedefinin **kendi hücresi** hiçbir zaman yürünebilir değildir (biri/bir şey orada duruyor). Bu yüzden saldırırken `MoveTowardRange` kullanılıyor: hedefin etrafında, saldırı menzili içinde kalan **en yakın yürünebilir hücreyi** arayıp oraya gidiyor (`TryFindApproachCell`).

Eğer öyle bir hücre yoksa (menzil, grid çözünürlüğüne göre çok küçükse ya da hedef tamamen kuşatılmışsa), asker olduğu yerde kalmasın diye `mover.MoveTowards(...)` ile **düz hat üzerinde** hedefe doğru küçük bir adım atıyor (pathfinding'i bypass eden ham bir fiziksel hareket — Box2D çarpışması yine de gerçek üst üste binmeyi engelliyor).

**Neden pathfinding retry'ı throttle edilmiş (`nextPathRetryTime`)** ama düz-hat nudge'ı her tick çalışıyor: tam grid taraması (100x100 hücrede ~10.000 düğüm) ucuz değil; hedef ulaşılamazken bunu her fizik tick'inde tekrar çalıştırmak oyunun donmasına sebep olan orijinal hatalardan biriydi. Düz-hat hareketi ise çok ucuz bir işlem, o yüzden throttle'a gerek yok.

## 6. Saldırı sistemi

`Soldier.AttackRoutine` bir coroutine döngüsü:

1. Hedef menzil dışındaysa → yaklaş (bölüm 5).
2. Menzil içindeyse → dur, mermi görseli oynat (`ProjectileManager`), hasar ver, `data.AttackInterval` kadar bekle.
3. Hedef ölürse ya da null olursa döngü biter.

`Attack(IDamageable target)` ayrı bir public metod — `IAttacker` arayüzünün parçası, `InfoPanelController`'ın "bu birim saldırgan mı" diye tip kontrolü yapabilmesi için (`selected is IAttacker attacker`).

Ölüm anında (`HandleDeath`, hem `Building` hem `Unit`'te ayrı ayrı override edilmiş): grid'deki alan serbest bırakılıyor, patlama efekti oynatılıyor (sadece binalarda — `Building.HandleDeath`), ve nesne pool'a geri veriliyor (`Destroy` değil!).

## 7. Seçim ve komut ayrımı

Burada bilinçli bir sorumluluk ayrımı var:

- `SelectionManager`: **sadece** sol tık ile seçim yapar. Neyin seçili olduğunu (`Selected`) tutar, `OnSelectionChanged` event'i yayınlar.
- `PlayerCommandController`: **sadece** sağ tık komutlarını yorumlar (hareket mi saldırı mı) ve seçili nesneye iletir.

Bu ikisi başta tek bir sınıftı; ayrılmasının sebebi tek-sorumluluk (SOLID: SRP) ve seçili nesnenin **somut tipini bilmeden** komut gönderebilmek. `PlayerCommandController` şu kontrolü yapıyor:

```csharp
if (!(SelectionManager.Instance.Selected is ICommandable commandable)) return;
```

Yani sadece `ICommandable`'ı **implemente eden** nesneler (şu an sadece `Soldier`) komut alabiliyor — bir bina seçiliyken sağ tık hiçbir şey yapmıyor. Sağ tıklanan noktada bir hedef varsa (`FindEntityAt`) ve bu hedef seçili birimin kendisi değilse saldırı, değilse hareket komutu gönderiliyor.

## 8. Bina yerleştirme

`BuildingPlacementController` fare her hareket ettiğinde iki ayrı geçerlilik kontrolü yapıyor:

```csharp
bool isValid = grid.IsAreaFree(originCell, pendingData.FootprintSize)
    && !OverlapsUnit(footprintCenter, footprintWorldSize);
```

**Neden iki ayrı kontrol?** `grid.IsAreaFree` sadece **occupancy map**'e bakıyor — bu, bir birimin en son "claim" ettiği hücreyi yansıtıyor, ama birim hareket halindeyken gerçek pozisyonu bir fizik adımı kadar geride kalabiliyor. `OverlapsUnit` ise gerçek zamanlı `Physics2D.OverlapBoxAll` ile canlı collider'lara bakıyor — böylece hareket halindeki bir birimin üzerine bina bırakılıp onu içeride hapsetmek engelleniyor.

## 9. UI mimarisi

`InfoPanelController`/`ProductionMenuController` (mantık) ile `InfoPanelView`/`ProductionMenuItemView` (sadece Unity UI bileşenlerine dokunan kod) ayrılmış — controller hiçbir zaman `Text`/`Image` gibi UI tiplerini bilmiyor, sadece view'ın metodlarını çağırıyor (`view.Show(...)`, `view.UpdateHealth(...)`). Bu, view'ı değiştirmeden (örn. TextMeshPro'ya geçmek) controller'a dokunmadan yapılabilmesini sağlıyor.

### `RecyclingScrollView` — sonsuz kaydırma nasıl çalışıyor

Üretim menüsünde kaç bina olursa olsun sabit sayıda **fiziksel** hücre (`cellSlots`) var — görünür alanı dolduracak kadar + birkaç tampon (`bufferRows`). Kaydırma her değiştiğinde (`HandleScrollChanged`):

1. `content.anchoredPosition`'ı normalize et (çok kaydıysa döngüsel olarak sar — `WrapContentPosition`).
2. Hangi "ham" satırların görünür olduğunu hesapla (`firstVisibleIndex`).
3. Her fiziksel hücrenin daha önce hangi indexi gösterdiğini (`boundRawIndex`) kontrol et; değişmediyse hiçbir şey yapma (gereksiz `Bind` çağrısını engeller).
4. Değiştiyse, o hücreyi yeni veriye **yeniden bağla** (`bindItem`) — yani hücre nesnesi hiç yok edilmiyor, sadece içeriği değişiyor.

`dataIndex = ((rawIndex % itemCount) + itemCount) % itemCount` satırı, negatif `rawIndex` durumunda C#'ın `%` operatörünün negatif sonuç verebilmesini telafi ediyor (gerçek bir sonsuz döngü hissi için).

## 10. Nesne havuzlama

`ObjectPoolManager` tek, genel amaçlı bir pool — prefab'a göre ayrı kuyruklar tutuyor (`Dictionary<GameObject, Queue<GameObject>>`). `Get`/`Release` her yerde aynı: bina, birim, mermi, patlama, UI liste elemanı hepsi bunu kullanıyor. `EffectPooler<T>` bunun ince bir sarmalayıcısı — `Projectile`/`Explosion` gibi kod-içi (prefab asset'i olmayan, `new GameObject(...)` ile oluşturulan) template'ler için.

**Neden `Destroy` yerine hep `Release`/pool kullanılıyor:** Sık sık spawn/despawn olan nesneler (mermi, patlama, birim) için `Instantiate`/`Destroy` GC baskısı ve performans maliyeti yaratır — ayrıca spec'in "SetPass call'ları 20'nin altında tut" gereksinimiyle de örtüşüyor (daha az obje oluşturma/yok etme, daha stabil frame).

## 11. Singleton altyapısı

`Singleton<T>` (`Core/Singleton.cs`) generic bir taban sınıf — `GameManager`, `EntityFactory`, `ObjectPoolManager`, `SelectionManager`, `PlayerCommandController`, `ExplosionManager`, `ProjectileManager`, `BuildingPlacementController` hepsi bunu kullanıyor. `Instance` getter'ı sahnede yoksa **otomatik oluşturuyor** (`FindFirstObjectByType` başarısız olursa yeni bir `GameObject` yaratıp component ekliyor) — bu yüzden hangi sırayla `Awake()` çalışırsa çalışsın, `X.Instance` her zaman güvenli.

**Test yazarken dikkat edilmesi gereken nokta:** Bu singleton'lar test ortamında da aynı static alanı paylaşıyor. Bir testin assertion'ı başarısız olup (exception fırlatıp) o testin sonundaki manuel `DestroyImmediate` temizliği çalışmazsa, o singleton'ın static referansı **bir sonraki teste sızıyor** — bu proje geçmişinde tam olarak böyle bir zincirleme test hatasına yol açtı (bkz. proje hafızasındaki "Full PlayMode suite run" notu). Yeni bir test yazarken bu riski aklında tut: bir testin arada sırada garip, kendi mantığıyla alakasız görünen bir hata vermesi, aslında önceki bir testin sızıntısı olabilir — `-testFilter` ile o testi tek başına çalıştırıp doğrulamak en hızlı yöntem.

## 12. Testler

`Assets/Tests/PlayMode/` altında NUnit tabanlı testler var. İki türü var:
- `[Test]`: senkron, saf mantık (örn. `AStarPathfinderTests`, `HealthTests`, `GridOccupancyMapTests`).
- `[UnityTest]` (coroutine döner, `IEnumerator`): en az bir `yield` gerektiren, Rigidbody2D/fizik veya coroutine'e bağlı davranışlar (`UnitMoverTests`, `SoldierAttackTests`).

**Önemli kural (bu projede birkaç kez tekrar keşfedildi):** Rigidbody2D/`MovePosition` ile hareket eden bir şeyi test ederken `yield return null` (Update frame'i) değil, `yield return new WaitForFixedUpdate()` kullanılmalı — fizik sadece `FixedUpdate`'te uygulanıyor, `Update` frame'lerinde beklemek testi zamanlamaya duyarlı (flaky) hale getiriyor.

Batchmode'da tüm suite'i çalıştırmak için:
```
Unity -batchmode -nographics -projectPath . -runTests -testPlatform PlayMode -testResults sonuc.xml -logFile log.txt
```
(İnteraktif Editor kapalıyken `-licensingIpc <isim>` parametresi gerekebilir; Unity Hub'ın açık bıraktığı lisans istemcisinin named pipe adını `pgrep`/`ps` ile bulabilirsiniz.)
