public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }

    public abstract char MapSymbol { get; }

    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

    public abstract string Interact(Player player);
}

public class Monster : GameObject
{
    private const int Damage = 10;

    public override char MapSymbol => 'M';

    public Monster(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        int damage = player.TakeDamage(Damage);

        if (damage < Damage)
        {
            return $"Монстр атаковал. Здоровье: {player.Health}.";
        }

        return $"Монстр нанёс {Damage} урона. Здоровье: {player.Health}.";
    }
}

public class Campfire : GameObject
{
    private const int HealAmount = 5;

    public override char MapSymbol => 'F';

    public Campfire(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        int healed = player.Heal(HealAmount);

        if (healed == 0)
        {
            return "У игрока уже полное здоровье.";
        }

        return $"Костёр восстановил {healed} здоровья. Здоровье: {player.Health}.";
    }
}

public class Chest : GameObject
{
    private bool _isOpen;

    public override char MapSymbol => _isOpen ? 'c' : 'C';

    public Chest(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        if (_isOpen)
        {
            return "Сундук уже открыт.";
        }

        _isOpen = true;

        return "Сундук открыт.";
    }
}