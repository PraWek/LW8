using System;
using System.IO;
using System.Xml.Serialization;
using MyClassLibrary;

namespace SerializationApp
{
    /// <summary>
    /// приложение для демонстрации XML-сериализации и десериализации объектов класса Animal
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// точка входа программы
        /// </summary>
        /// <param name="args">аргументы командной строки (не используются)</param>
        public static void Main(string[] args)
        {
            try
            {
                Animal myAnimal = new Cow("Бурёнка", "Россия")
                {
                    HideFromOtherAnimals = false
                };

                string xmlPath = Path.Combine(AppContext.BaseDirectory, "animal.xml");

                SerializeAnimal(myAnimal, xmlPath);
                Console.WriteLine($"Объект сериализован в файл: {xmlPath}");

                Animal? deserialized = DeserializeAnimal(xmlPath);
                if (deserialized != null)
                {
                    Console.WriteLine("\nОбъект успешно десериализован:");
                    Console.WriteLine($"Имя: {deserialized.Name}");
                    Console.WriteLine($"Страна: {deserialized.Country}");
                    Console.WriteLine($"Классификация: {deserialized.Classification}");
                    Console.WriteLine($"Любимая еда: {deserialized.GetFavouriteFood()}");
                    deserialized.SayHello();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        /// <summary>
        /// выполняет XML-сериализацию объекта Animal
        /// </summary>
        /// <param name="animal">экземпляр животного</param>
        /// <param name="path">путь для сохранения XML</param>
        /// <exception cref="IOException">если не удаётся записать файл</exception>
        private static void SerializeAnimal(Animal animal, string path)
        {
            var serializer = new XmlSerializer(typeof(Animal));
            using FileStream fs = new FileStream(path, FileMode.Create);
            serializer.Serialize(fs, animal);
        }

        /// <summary>
        /// выполняет XML-десериализацию объекта Animal
        /// </summary>
        /// <param name="path">путь к XML-файлу</param>
        /// <returns>восстановленный объект Animal</returns>
        /// <exception cref="FileNotFoundException">если файл не найден</exception>
        private static Animal? DeserializeAnimal(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Файл XML не найден", path);
            var serializer = new XmlSerializer(typeof(Animal));
            using FileStream fs = new FileStream(path, FileMode.Open);
            return serializer.Deserialize(fs) as Animal;
        }
    }
}
