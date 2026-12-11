using System;

public class Player
{
    private const int MaxHealth = 30;
    private int _health = MaxHealth;

    public int Health => _health;

    public int TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage));
        }

        int actualDamage = Math.Min(damage, _health);
        _health -= actualDamage;

        return actualDamage;
    }

    public int Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        int actualHeal = Math.Min(amount, MaxHealth - _health);
        _health += actualHeal;

        return actualHeal;
    }
}