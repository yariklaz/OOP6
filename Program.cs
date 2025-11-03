using System.Text.Json;
using System.Text.Json.Serialization;


namespace OOP6
{
    public class PublishingHouse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Adress { get; set; }
    }

    public class Book
    {
        [JsonIgnore]
        public int PublishingHouseId { get; set; }

        [JsonPropertyName("PublishingHouseId")]
        public int PublishingHouseId_ForDeserialization
        {
            set { PublishingHouseId = value; }
        }

        [JsonPropertyName("Name")]
        public string Title { get; set; }

        public PublishingHouse PublishingHouse { get; set; }
    }

    class Program
    {
        static void Main()
        {
            string path = "books.json";

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл books.json не знайдено :(");
                return;
            }

            string jsonText = File.ReadAllText(path);

            JsonSerializerOptions optRead = new JsonSerializerOptions();
            optRead.PropertyNameCaseInsensitive = true;

            List<Book> books = JsonSerializer.Deserialize<List<Book>>(jsonText, optRead);

            Console.WriteLine("Після зчитування");
            foreach (Book b in books)
            {
                Console.WriteLine($"Title: {b.Title}");
                Console.WriteLine($"HouseId: {b.PublishingHouseId}");
                Console.WriteLine($"Publisher: {b.PublishingHouse?.Name}");
            }

            JsonSerializerOptions optWrite = new JsonSerializerOptions();
            optWrite.WriteIndented = true;

            string newJson = JsonSerializer.Serialize(books, optWrite);

            Console.WriteLine("\nНовий JSON");
            Console.WriteLine(newJson);

            File.WriteAllText("books_out.json", newJson);
            Console.WriteLine("\nФайл books_out.json створено");
        }
    }
}
