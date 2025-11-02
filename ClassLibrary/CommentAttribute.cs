using System;

namespace MyClassLibrary
{
    /// <summary>
    /// пользовательский атрибут для добавления комментария к классам
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class CommentAttribute : Attribute
    {
        /// <summary>текст комментария</summary>
        public string Comment { get; }

        /// <summary>создаёт атрибут с заданным комментарием</summary>
        /// <param name="comment">текст комментария</param>
        public CommentAttribute(string comment) => Comment = comment;
    }
}
