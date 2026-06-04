using ToTheHome.Characters;
using ToTheHome.Interfaces;

namespace ToTheHome.Items
{
    abstract class Item
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; }
    }
    class Potion : Item, IUsable
    {
        public int HealAmount { get; private set; }

        public Potion()
        {
            Name = "응급 치료제";
            Description = "체력을 회복한다.";

            HealAmount = 30;
        }

        public void Use(Player player)
        {
            Console.WriteLine($"{player.Name}이 치료제를 사용했다!");
        }
    }
    class Inventory
    {
        private List<Item> items = new List<Item>();

        public void AddItem(Item item)
        {
            items.Add(item);

            Console.WriteLine($"{item.Name} 획득!");
        }

        public void ShowItems()
        {
            Console.WriteLine("===== 인벤토리 =====");

            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {items[i].Name}");
            }
        }
    }
}