using System;

namespace OOP4
{
    internal sealed class Comment
    {
        private const int MAX_AGE_IN_DAYS = 43800;
        private const int MIN_AGE_IN_DAYS = 0;
        private const int MAX_TEXT_LENGTH = 1000;

        public string Text { get; }
        public User User { get; }
        public DateTime PublishDate { get; }

        public Comment(string text, User user, DateTime publishDate)
        {
            ErrorCheck.BiggerCheck(text.Length, MAX_TEXT_LENGTH, nameof(text));

            Text = ErrorCheck.EmptyCheck(text, nameof(text));
            User = ErrorCheck.NullCheck(user, nameof(user));
            PublishDate = ErrorCheck.DateCheck(publishDate, MIN_AGE_IN_DAYS, MAX_AGE_IN_DAYS, nameof(publishDate));
        }

        public override string ToString()
        {
            return $"Text:{Text}, User:{User.FullName}, Publish date:{PublishDate.ToString("d")}";
        }

        public override bool Equals(object obj)
        {
            Comment other = obj as Comment;

            if (other == null)
                return false;

            return Text == other.Text && User == other.User && PublishDate == other.PublishDate;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Text.GetHashCode();
            hash = hash * 31 + User.GetHashCode();
            hash = hash * 31 + PublishDate.GetHashCode();
            return hash;
        }
    }
}
