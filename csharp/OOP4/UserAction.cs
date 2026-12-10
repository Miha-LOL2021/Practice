using System;

namespace OOP4
{
    internal sealed class UserAction
    {
        private const int ID_LENGTH = 6;

        public TypeOfAction TypeOfAction { get; }
        public string BIO { get; }
        public DateTime DateOfAction { get; }
        public Post Post { get; }
        public Comment Comment { get; }
        public Connection Connection { get; }

        public UserAction(TypeOfAction typeOfAction, string bio)
        {
            ErrorCheck.EmptyCheck(bio, nameof(bio));

            TypeOfAction = typeOfAction;
            BIO = bio;
            DateOfAction = DateTime.Now;
        }

        public UserAction(TypeOfAction typeOfAction, Connection connection)
        {
            ErrorCheck.NullCheck(connection, nameof(connection));

            TypeOfAction = typeOfAction;
            Connection = connection;
            DateOfAction = DateTime.Now;
        }

        public UserAction(TypeOfAction typeOfAction, Post post)
        {
            ErrorCheck.NullCheck(post, nameof(post));

            TypeOfAction = typeOfAction;
            Post = post;
            DateOfAction = DateTime.Now;
        }

        public UserAction(TypeOfAction typeOfAction, Post post, Comment comment)
        {
            ErrorCheck.NullCheck(post, nameof(post));
            ErrorCheck.NullCheck(comment, nameof(comment));

            TypeOfAction = typeOfAction;
            Post = post;
            Comment = comment;
            DateOfAction = DateTime.Now;
        }

        public override string ToString()
        {
            return $"Type of action:{TypeOfAction}, Date of action:{DateOfAction.ToString("d")}";
        }

        public override bool Equals(object obj)
        {
            UserAction other = obj as UserAction;

            if (other == null)
                return false;

            return DateOfAction == other.DateOfAction;
        }

        public override int GetHashCode()
        {
            return DateOfAction.GetHashCode();
        }
    }
}
