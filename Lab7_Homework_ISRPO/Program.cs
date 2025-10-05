namespace Lab7_Homework_ISRPO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Book book = new();
            //book.PrintInfo();

            //Book book2 = new Book("Eugene Onegin", "A. S. Pushkin", 1836, true);
            //book2.PrintInfo();

            //BankAccount account = new BankAccount();
            //account.Deposit(1000);
            //account.Withdraw(500);
            //account.PrintBalance();

            //Car car = new Car("Toyota", 300);
            //car.Accelerate(120);
            //car.Brake();

            //Dice dice = new Dice();
            //Dice dice12 = new Dice();
            //dice.RollPrint();
            //dice12.RollPrint();

            Character warrior = new Character(140, 25);
            Character magician = new Character(150, 45);
            Character archer = new Character(100, 20);

            Console.WriteLine($"Воин: здоровье - {warrior.health}, мана - {warrior.mana}");
            warrior.Attack();
            Console.WriteLine($"Маг: здоровье - {magician.health}, мана - {magician.mana}");
            magician.Attack();
            Console.WriteLine($"Лучник: здоровье - {archer.health}, мана - {archer.mana}");
            archer.Attack();
        }
    }
}
