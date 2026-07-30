using NUnit.Framework;

public class HealthTests
{
    [Test]
    public void TakeDamage_ReducesCurrentHealth()
    {
        var health = new Health(10);

        health.TakeDamage(3);

        Assert.AreEqual(7, health.CurrentHealth);
    }

    [Test]
    public void TakeDamage_ClampsAtZero_AndDoesNotGoNegative()
    {
        var health = new Health(5);

        health.TakeDamage(999);

        Assert.AreEqual(0, health.CurrentHealth);
        Assert.IsTrue(health.IsDead);
    }

    [Test]
    public void TakeDamage_AtLethalAmount_FiresOnDeathExactlyOnce()
    {
        var health = new Health(10);
        int deathCount = 0;
        health.OnDeath += () => deathCount++;

        health.TakeDamage(10);
        health.TakeDamage(5);

        Assert.AreEqual(1, deathCount);
    }

    [Test]
    public void TakeDamage_FiresOnHealthChanged_WithCorrectValues()
    {
        var health = new Health(10);
        int reportedCurrent = -1;
        int reportedMax = -1;
        health.OnHealthChanged += (current, max) =>
        {
            reportedCurrent = current;
            reportedMax = max;
        };

        health.TakeDamage(4);

        Assert.AreEqual(6, reportedCurrent);
        Assert.AreEqual(10, reportedMax);
    }
}
