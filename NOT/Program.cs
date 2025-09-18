using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    class Note
    {
        public string Text { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }

        public override string ToString()
        {
            return $"[{Date.ToShortDateString()}] ({Category}) {Text}";
        }
    }

    static string filePath = "notes.txt";

    static void Main()
    {
        List<Note> notes = new List<Note>();

        // Dosyadan notları oku
        if (File.Exists(filePath))
        {
            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split('|');
                if (parts.Length == 3)
                {
                    notes.Add(new Note
                    {
                        Date = DateTime.Parse(parts[0]),
                        Category = parts[1],
                        Text = parts[2]
                    });
                }
            }
        }

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- Gelişmiş Not Alma Uygulaması ---");
            Console.WriteLine("1. Not Ekle");
            Console.WriteLine("2. Notları Göster");
            Console.WriteLine("3. Not Sil");
            Console.WriteLine("4. Not Ara");
            Console.WriteLine("5. Çıkış");
            Console.Write("Seçiminiz: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Kategori girin (Örn: Kişisel, İş, Ödev): ");
                    string category = Console.ReadLine();
                    Console.Write("Notunuzu girin: ");
                    string text = Console.ReadLine();

                    notes.Add(new Note
                    {
                        Text = text,
                        Category = category,
                        Date = DateTime.Now
                    });

                    SaveNotes(notes);
                    Console.WriteLine("Not eklendi!");
                    break;

                case "2":
                    Console.WriteLine("\n--- Notlar ---");
                    if (notes.Count == 0)
                    {
                        Console.WriteLine("Henüz not eklenmemiş.");
                    }
                    else
                    {
                        for (int i = 0; i < notes.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {notes[i]}");
                        }
                    }
                    break;

                case "3":
                    Console.Write("Silmek istediğiniz notun numarasını girin: ");
                    if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= notes.Count)
                    {
                        notes.RemoveAt(index - 1);
                        SaveNotes(notes);
                        Console.WriteLine("Not silindi!");
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz numara!");
                    }
                    break;

                case "4":
                    Console.Write("Aramak istediğiniz kelimeyi girin: ");
                    string keyword = Console.ReadLine();
                    var results = notes.Where(n => n.Text.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                                                || n.Category.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

                    if (results.Count == 0)
                    {
                        Console.WriteLine("Aramanızla eşleşen not bulunamadı.");
                    }
                    else
                    {
                        Console.WriteLine("\n--- Arama Sonuçları ---");
                        foreach (var note in results)
                        {
                            Console.WriteLine(note);
                        }
                    }
                    break;

                case "5":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Geçersiz seçim!");
                    break;
            }
        }

        Console.WriteLine("Uygulamadan çıkılıyor...");
    }

    static void SaveNotes(List<Note> notes)
    {
        List<string> lines = notes.Select(n => $"{n.Date}|{n.Category}|{n.Text}").ToList();
        File.WriteAllLines(filePath, lines);
    }
}
