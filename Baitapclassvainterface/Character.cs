namespace Baitapclassvainterface;

public abstract class Character
{
    public int Id {get; protected set;}
    public string Name {get; protected set;}
    public int HP {get; set;}
    public int AttackPower {get; protected set;}
    public abstract void ShowInfo();

    public Character(int Id, string name, int hp, int attackPower)
    {
        this.Id = Id;
        this.Name = name;
        this.HP = hp;
        this.AttackPower = attackPower;
    }
}