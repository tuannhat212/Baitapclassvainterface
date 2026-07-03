namespace Baitapclassvainterface;

public class Warrior : Character, IAttack
{
    public Warrior(int Id, string name, int hp, int attackPower) : base(Id, name, hp, attackPower){}
    public override void ShowInfo()
    {
        Console.WriteLine("Warrior");
        Console.WriteLine($"Name : {Name}");
        Console.WriteLine($"HP : {HP}");
        Console.WriteLine($"Attack : {AttackPower}");
    }

    public void Attack(Character target)
    {
        Console.WriteLine($"{Name} attack {target.Name}"); 
        target.HP -= AttackPower;
        if (target.HP <= 0)
        {
            target.HP = 0;
            Console.WriteLine($"{target.Name} loses {AttackPower} HP");
            Console.WriteLine($"{target.Name} đã bị hạ gục.");
        }
        else
        {
            Console.WriteLine($"{target.Name} loses {AttackPower} HP");
            Console.WriteLine($"{target.Name} HP: {target.HP}");
        }
    }
}   