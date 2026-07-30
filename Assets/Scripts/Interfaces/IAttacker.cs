public interface IAttacker
{
    int AttackDamage { get; }
    float AttackRange { get; }

    void Attack(IDamageable target);
}
