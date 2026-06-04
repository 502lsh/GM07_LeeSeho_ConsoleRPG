using ToTheHome.Characters;

namespace ToTheHome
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
                Console.WriteLine("2. 회복 아이템");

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
                Console.WriteLine("당신은 집에 돌아가지 못했다...");
            }
            else
            {
                Console.WriteLine($"{monster.Name} 처치!");
                player.GainExp(monster.RewardExp);
            }
        }
    }
}