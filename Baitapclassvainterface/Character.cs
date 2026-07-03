namespace Baitapclassvainterface;

public abstract class Character
{
    private int id; 

    public int Id
    {
        get
        {
            return id;
        }
        set
        {
            id = value;
        }
    }
    private string name; 
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            name = value;
        }
    }
    private int hp;
    public int HP 
    {
        get
        {
            return hp;
        }
        set
        {
            if (value < 0) hp = 0;
            else hp = value;
        }
    }

    private int attackPower;

    public int AttackPower
    {
        get
        {
            return attackPower;
        }
        set
        {
            if (value < 0) attackPower = 0;
            else attackPower = value;
        }
    }
    public abstract void ShowInfo();

    public Character(int Id, string name, int hp, int attackPower)
    {
        this.Id = Id;
        this.Name = name;
        this.HP = hp;
        this.AttackPower = attackPower;
    }
}