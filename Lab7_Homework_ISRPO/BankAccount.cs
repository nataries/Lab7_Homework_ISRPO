namespace Lab7_Homework_ISRPO
{
    internal class BankAccount
    {
        public string? AccountNumber;
        private decimal balance;

        public void Deposit(decimal amount) {
            if (amount < 0)
            {
                Console.WriteLine("Баланс можно пополнить только положительной суммой денег");
            }
            else
            {
                this.balance += amount;
                Console.WriteLine($"Баланс пополнен на сумму {amount} рублей");
            }
        }

        public void Withdraw(decimal amount) {
            if (amount > this.balance)
            {
                Console.WriteLine("Недостаточно средств для снятия денег");
            }
            else if (amount < 0) {
                Console.WriteLine("Операция недоступна");
            }
            else
            {
                this.balance -= amount;
                Console.WriteLine($"Снято {amount} рублей");
            }
        }

        public void PrintBalance() {
            Console.WriteLine($"Текущий баланс:{this.balance} рублей");
        }
    }
}
