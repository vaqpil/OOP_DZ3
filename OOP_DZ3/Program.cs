abstract class Document
{
    public string Author { get; set; }

    public abstract void Render();
}

class TextDocument : Document
{
    public string Content { get; set; }

    public override void Render()
    {
        Console.WriteLine($"[Текст] Автор: {Author}");
        Console.WriteLine($"Содержимое: {Content}");
    }
}

class ImageDocument : Document
{
    public string Resolution { get; set; }

    public override void Render()
    {
        Console.WriteLine($"[Изображение] Автор: {Author}");
        Console.WriteLine($"Рендеринг изображения с разрешением {Resolution}");
    }
}

class Program
{
    static void Main()
    {
        List<Document> documents = new List<Document>();

        TextDocument doc1 = new TextDocument();
        doc1.Author = "Лев Толстой";
        doc1.Content = "Все счастливые семьи похожи друг на друга...";
        documents.Add(doc1);

        ImageDocument doc2 = new ImageDocument();
        doc2.Author = "Иван Шишкин";
        doc2.Resolution = "3558x2180";
        documents.Add(doc2);

        TextDocument doc3 = new TextDocument();
        doc3.Author = "Михаил Булгаков";
        doc3.Content = "В белом плаще с кровавым подбоем...";
        documents.Add(doc3);

        Console.WriteLine("--- Рендеринг документов ---");
        Console.WriteLine("Начинаю рендеринг...");

        foreach (Document doc in documents)
        {
            Console.WriteLine("--------------------");
            doc.Render();
        }

        Console.ReadLine();
    }
}
