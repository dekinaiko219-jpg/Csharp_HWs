using System;
public class Monster
{
    public string Name;
    public int HP;
    public event Action<string>? Died;
    public Monster(string name, int hp)
    {
        Name = name;
        HP = hp;
    }
    public void TakeDamage(int damage)
    {
        if (HP <= 0)
        {
            return;
        }
        HP -= damage;
        if (HP < 0)
        {
            HP = 0;
        }
        if (HP == 0)
        {
            Died?.Invoke(Name);
        }
    }
}
public class Program
{
    static void LogDeath(string name)
    {
        Console.WriteLine($"[Лог] Монстр {name} убит");
    }
    static void GiveExperience(string name)
    {
        Console.WriteLine($"[Опыт] +50 за {name}");
    }
    static void Main()
    {
        Monster goblin = new Monster("Гоблин", 30);
        goblin.Died += LogDeath;
        goblin.Died += GiveExperience;
        goblin.TakeDamage(15);
        goblin.TakeDamage(20);
    }
}