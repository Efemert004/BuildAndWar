using System;

public interface IDamageable
{
    int CurrentHealth { get; }
    int MaxHealth { get; }
    bool IsDead { get; }

    event Action<int, int> OnHealthChanged;
    event Action OnDeath;

    void TakeDamage(int amount);
}
