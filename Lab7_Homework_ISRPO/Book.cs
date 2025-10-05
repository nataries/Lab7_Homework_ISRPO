namespace Lab7_Homework_ISRPO
{
    internal class Book
    {
        public string? title;
        public string? author;
        public int year;
        public bool IsAvailable;

        public Book() {
            Console.WriteLine("Создание новой книги");
            title = "Неизвестно";
            author = "Не указан";
            year = 0;
            IsAvailable = false;
        }

        public Book(string title, string author, int year, bool IsAvailable) { this.title = title; this.author = author; this.year = year; this.IsAvailable = IsAvailable; }
        public void PrintInfo() {
            string available; 
            if (IsAvailable) {
                available = "Да";
            } else { available = "Нет"; };
            Console.WriteLine($"Название: {title}, Автор: {author}, Год: {year}, Доступно:{available}");
        }
    }
}
