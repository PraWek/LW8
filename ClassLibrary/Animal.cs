using System;
using System.Xml.Serialization;

namespace MyClassLibrary
{
    /// <summary>
    /// абстрактный базовый класс для животных
    /// </summary>
    [Serializable]
    [XmlInclude(typeof(Cow))]
    [XmlInclude(typeof(Lion))]
    [XmlInclude(typeof(Pig))]
    [Comment("базовый абстрактный класс Animal")]
    public abstract class Animal
    {
        /// <summary>страна происхождения</summary>
        public string Country { get; init; }

        /// <summary>имя животного</summary>
        public string Name { get; init; }

        /// <summary>прятать ли от других животных</summary>
        public bool HideFromOtherAnimals { get; set; }

        /// <summary>классификация животного</summary>
        public eClassificationAnimal Classification { get; init; }

        /// <summary>конструктор без параметров для XML-сериализации</summary>
        protected Animal() { }

        /// <summary>создаёт экземпляр животного</summary>
        /// <param name="name">имя</param>
        /// <param name="country">страна происхождения</param>
        /// <param name="classification">классификация животного</param>
        protected Animal(string name, string country, eClassificationAnimal classification)
        {
            Name = name;
            Country = country;
            Classification = classification;
            HideFromOtherAnimals = false;
        }

        /// <summary>разбирает объект на составляющие</summary>
        /// <param name="name">имя животного</param>
        /// <param name="country">страна происхождения</param>
        public void Deconstruct(out string name, out string country)
        {
            name = Name;
            country = Country;
        }

        /// <summary>возвращает классификацию животного</summary>
        /// <returns>значение перечисления eClassificationAnimal</returns>
        public eClassificationAnimal GetClassificationAnimal() => Classification;

        /// <summary>возвращает любимую еду животного</summary>
        /// <returns>значение перечисления eFavoriteFood</returns>
        public abstract eFavoriteFood GetFavouriteFood();

        /// <summary>произносит приветствие животного</summary>
        public abstract void SayHello();
    }
}
