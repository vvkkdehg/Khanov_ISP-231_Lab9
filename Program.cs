using MyClass;
using Newtonsoft.Json;
using System;
using HtmlAgilityPack;

namespace Khanov_ISP_231_Lab9
{
    internal class Program
    {
        static async Task Main()
        {
            //Person2 person = new("Vlad");
            //Fruit apple = new() { Name = "Apple", Quantity = 10 };
            //string json = JsonConvert.SerializeObject(apple);
            //Console.WriteLine($"JSON: {json}");
            //var deserialized = JsonConvert.DeserializeObject<Fruit>(json);
            //Console.WriteLine($"{deserialized.Name}, {deserialized.Quantity}");

            Console.Write("Введите URL сайта: ");
            string? url = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(url))
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string html = await client.GetStringAsync(url);
                    HtmlDocument document = new();
                    document.LoadHtml(html);
                    var title = document.DocumentNode.SelectSingleNode("//title");
                    if (title != null)
                    {
                        Console.WriteLine($"Заголовок: {title.InnerText}");
                    }
                    else
                    {
                        Console.WriteLine("Заголовок не найден");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                Console.WriteLine("URL не может быть пустым!");
            }
        }
    }
    public class Fruit
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
    }
}
