using ToTheHome.Core;
using ToTheHome.Items;


namespace ToTheHome.Characters
{
    abstract class Character
    {
        public string Name { get; protected set; }

        public int MaxHp { get; protected set; }
        public int Hp { get; protected set; }

        public int Attack { get; protected set; }
        public int Defense { get; protected set; }

        public bool IsDead => Hp <= 0;

        public virtual void TakeDamage(int damage)
        {
            Hp -= damage;

            if (Hp < 0)
                Hp = 0;
        }

        public abstract void AttackTarget(Character target);

        public virtual void ShowStatus()
        {
            Console.WriteLine($"{Name} HP : {Hp}/{MaxHp}");
        }
    }
    class Player : Character
    {
        public int Level { get; private set; }
        public int Exp { get; private set; }

        public Inventory Inventory { get; private set; }

        public Player(string name)
        {
            Name = name;

            Level = 1;

            MaxHp = 100;
            Hp = MaxHp;

            Attack = 5;
            Defense = 10;

            Inventory = new Inventory();
        }

        public override void AttackTarget(Character target)
        {
            int roll = Dice.Roll(20);

            Console.WriteLine($"{Name}의 공격!");
            Console.WriteLine($"주사위 결과 : {roll}");

            if (roll + Attack >= target.Defense)
            {
                int damage = Dice.Roll(6) + Attack;

                if (roll == 20)
                {
                    damage *= 2;
                    Console.WriteLine("치명타!");
                }

                Console.WriteLine($"{damage} 피해!");

                target.TakeDamage(damage);
            }
            else
            {
                Console.WriteLine("공격 실패!");
            }
        }

        public void GainExp(int exp)
        {
            Exp += exp;

            if (Exp >= 100)
            {
                LevelUp();
            }
        }

        private void LevelUp()
        {
            Level++;

            Exp = 0;

            MaxHp += 10;
            Hp = MaxHp;

            Attack += 2;

            Console.WriteLine("레벨 업!");
        }
    }
    abstract class Monster : Character
    {
        public int RewardExp { get; protected set; }
    }
    class Goblin : Monster
    {
        public Goblin()
        {
            Name = "광기 고블린";

            MaxHp = 30;
            Hp = MaxHp;

            Attack = 3;
            Defense = 10;

            RewardExp = 30;
        }

        public override void AttackTarget(Character target)
        {
            int roll = Dice.Roll(20);

            if (roll + Attack >= target.Defense)
            {
                int damage = Dice.Roll(4) + Attack;

                Console.WriteLine($"{Name} 공격!");
                Console.WriteLine($"{damage} 피해!");

                target.TakeDamage(damage);
            }
            else
            {
                Console.WriteLine($"{Name}의 공격 실패!");
            }
        }
    }
    class Boss : Monster
    {
        public Boss()
        {
            Name = "집을 막는 자";

            MaxHp = 200;
            Hp = MaxHp;

            Attack = 15;
            Defense = 15;

            RewardExp = 300;
        }

        public override void AttackTarget(Character target)
        {
            int roll = Dice.Roll(20);

            if (roll + Attack >= target.Defense)
            {
                int damage = Dice.Roll(12) + Attack;

                Console.WriteLine($"{Name}의 강력한 공격!");
                Console.WriteLine($"{damage} 피해!");

                target.TakeDamage(damage);
            }
            else
            {
                Console.WriteLine($"{Name}의 공격 실패!");
            }
        }
    }
}