namespace Lab7_Homework_ISRPO
{
    internal class Dice
    {
        static Random random = new Random();
        private int _sides;

        public Dice(int sides = 6) {this. _sides = sides; }
        public int Roll() {
            int num = random.Next(1, this._sides + 1);
            return num;
        }
        public void RollPrint() {
            Console.Write($"{_sides}-гранный кубик: ");
            for (int i = 0; i < 3; i++) {
                Console.Write(Roll() + " ");

            }
            Console.WriteLine();
        }
    }
}
