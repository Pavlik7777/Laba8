//Лабораторная работа №8
//Вариант 22
//Базовый уровень
Stack<Book> books = new Stack<Book>();
books.Push(new Book("Дядя Степа!", 500));
books.Push(new Book("Война и мир", 800));
books.Push(new Book("Ревизор", 590));
Console.Write("Введите название новой книги:");
string name = Console.ReadLine()!;
Console.Write("Введите цену новой книги:");
double price = double.Parse(Console.ReadLine()!);
books.Push(new Book(name, price));
Console.WriteLine("Содержимое стека:");
double Sum = 0;
foreach (var book in books)
{
    Console.WriteLine($"{book.Name}: {book.Price} руб.");
    Sum += book.Price;
}
double average = Sum / books.Count;
Console.WriteLine($"Средняя цена книг :{average:F2} руб.");
class Book
{
    public string? Name;
    public double Price;
    public Book(string? name, double price)
    {
        Name = name;
        Price = price;
    }
}