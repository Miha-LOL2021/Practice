using System;
using System.Collections.Generic;

namespace OOP4
{
    internal sealed class Post
    {
        private const int MAX_TEXT_LENGTH = 1000;

        private HashSet<User> _likes;
        private List<Comment> _comments;

        public string Text { get; }
        public User Author { get; }
        public Image Image { get; }
        public int CountOfLikes { get; private set; } = 0;
        public int CountOfComment { get; private set; } = 0;
        public IReadOnlySet<User> Likes => _likes;
        public IReadOnlyList<Comment> Comments => _comments;

        public Post(string text, User author)
        {
            ErrorCheck.EmptyCheck(text, nameof(text));
            ErrorCheck.BiggerCheck(text.Length, MAX_TEXT_LENGTH, nameof(text));

            Text = text;
            Author = ErrorCheck.NullCheck(author, nameof(author));

            _likes = new HashSet<User>();
            _comments = new List<Comment>();
        }

        public Post(string text, Image image, User author)
        {
            ErrorCheck.BiggerCheck(text.Length, MAX_TEXT_LENGTH, nameof(text));

            Text = ErrorCheck.EmptyCheck(text, nameof(text));
            Author = ErrorCheck.NullCheck(author, nameof(author));
            Image = ErrorCheck.NullCheck(image, nameof(image));

            _likes = new HashSet<User>();
            _comments = new List<Comment>();
        }

        public void Commenting(Comment comment) 
        {
            ErrorCheck.NullCheck(comment, nameof(comment));

            _comments.Add(comment);
            CountOfComment++;
        }
        public void DeleteComment(Comment comment)
        {
            ErrorCheck.NullCheck(comment, nameof(comment));

            if (!_comments.Contains(comment))
                throw new InvalidOperationException("You cannot delete comment if you not commenting this post");

            _comments.Remove(comment);
            CountOfComment--;
        }

        public void Like(User user)
        {
            ErrorCheck.NullCheck(user, nameof(user));

            if (!_likes.Add(user))
                throw new InvalidOperationException("You cannot like the same post twice");

            CountOfLikes++;
        }

        public void Unlike(User user)
        {
            ErrorCheck.NullCheck(user, nameof(user));

            if (!_likes.Contains(user))
                throw new InvalidOperationException("You cannot unlike post that you do not like");

            _likes.Remove(user);
            CountOfLikes--;
        }

        public override string ToString()
        {
            return $"Text:{Text}, Author:{Author.FullName}, Image:\n{Image}";
        }

        public override bool Equals(object obj)
        {
            Post other = obj as Post;

            if (other == null)
                return false;

            if(Image == null)
                return Text == other.Text && Author == other.Author;

            return Text == other.Text && Author == other.Author && Image == other.Image;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Text.GetHashCode();
            hash = hash * 31 + Author.GetHashCode();
            if (Image != null)
                hash = hash * 31 + Image.GetHashCode();
            return hash;
        }
    }
}
