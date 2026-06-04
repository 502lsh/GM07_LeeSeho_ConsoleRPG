using ToTheHome.Characters;

namespace ToTheHome.Managers
{
    class BattleSystem
    {
        public void StartBattle(Player player, Monster monster)
        {
            Console.Clear();

            Console.WriteLine($"{monster.Name} 등장!");

            while (!player.IsDead && !monster.IsDead)
            {
                Console.WriteLine();

                player.ShowStatus();
                monster.ShowStatus();

                Console.WriteLine();
                Console.WriteLine("1. 공격");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        player.AttackTarget(monster);
                        break;
                }

                if (monster.IsDead)
                    break;

                Console.WriteLine();

                monster.AttackTarget(player);

                Console.ReadKey();
                Console.Clear();
            }

            if (player.IsDead)
            {
                Console.WriteLine("집으로 돌아가지 못했다...");
            }
            else
            {
                Console.WriteLine($"{monster.Name} 처치!");

                player.GainExp(monster.RewardExp);
            }
        }
    }
    class GameManager
    {
        private Player player;
        private BattleSystem battleSystem;

        public void Start()
        {
            Console.WriteLine("===== TO THE HOME =====");
            Console.Write("이름 입력 : ");

            string name = Console.ReadLine();

            player = new Player(name);

            battleSystem = new BattleSystem();

            Intro();

            battleSystem.StartBattle(player, new Goblin());

            battleSystem.StartBattle(player, new Goblin());

            battleSystem.StartBattle(player, new Boss());

            Ending();
        }

        private void Intro()
        {
            Console.Clear();

            Console.WriteLine("퇴근 후 귀가하던 밤.");
            Console.WriteLine("도시는 괴물들로 가득 차 있었다.");
            Console.WriteLine("당신의 목표는 단 하나.");
            Console.WriteLine();
            Console.WriteLine("집으로 돌아간다.");

            Console.ReadKey();
        }

        private void Ending()
        {
            if (!player.IsDead)
            {
                Console.WriteLine();
                Console.WriteLine("마침내 집에 도착했다...");
                Console.WriteLine("ENDING : TO THE HOME");
            }
        }
    }
}