namespace Lab7_Homework_ISRPO
{
    internal class Car
    {
        public string? model;
        public int speed;
        public int maxSpeed;

        public Car(string model, int maxSpeed) { this.model = model; this.maxSpeed = maxSpeed; this.speed = 0; }
        public void Accelerate(int delta) {
            if ((delta + this.speed) > this.maxSpeed)
            {
                Console.WriteLine("Ваше значение превышает максимальную скорость, попробуйте ввести значение меньше");
            }
            else {
                this.speed += delta;
                Console.WriteLine($"Модель: {model}, Текущая скорость: {speed} км/ч");
            }
        }
        public void Brake() {
            this.speed = 0;
            Console.WriteLine($"После торможения: {speed} км/ч");
        }

    }
}
