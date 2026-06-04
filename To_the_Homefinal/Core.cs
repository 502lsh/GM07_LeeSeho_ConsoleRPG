namespace ToTheHome.Core
{
    static class Dice
    {
        private static Random random = new Random();

        public static int Roll(int dice)
        {
            return random.Next(1, dice + 1);
        }
    }
}