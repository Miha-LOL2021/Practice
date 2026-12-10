using System;
using System.Collections.Generic;

namespace OOP4
{
    internal sealed class User : Person
    {
        private const int MAX_MAIL_LENGTH = 32;
        private const int MIN_MAIL_LENGTH = 10;
        private const string MAIL_END = "@mail.com";
        private const int MAX_BIO_LENGTH = 500;

        private List<UserWorkplace> _userWorkplaces;
        private List<Post> _posts;
        private List<UserAction> _userActionsHistory;
        private Dictionary<string, Connection> _connectionsDictionary;

        public string BIO { get; private set; } = "Null";
        public bool IsPremium { get; private set; } = false;
        public string Mail { get; }
        public CreditCard CreditCard { get; }
        public IReadOnlyList<UserWorkplace> UserWorkplaces => _userWorkplaces;
        public IReadOnlyList<Post> Posts => _posts;
        public IReadOnlyList<UserAction> UserActionsHistory => _userActionsHistory;
        public IReadOnlyCollection<Connection> Connections => _connectionsDictionary.Values;

        public User(string name, string familyName, DateTime birthDate, Profession profession, string mail,  CreditCard creditCard, params UserWorkplace[] userWorkplaces) : base(name, familyName, birthDate, profession)
        {
            Mail = ErrorCheck.MailCheck(mail, MIN_MAIL_LENGTH, MAX_MAIL_LENGTH, MAIL_END, nameof(mail));
            CreditCard = ErrorCheck.NullCheck(creditCard, nameof(creditCard));

            _userWorkplaces = new List<UserWorkplace>(userWorkplaces);
            _posts = new List<Post>();
            _userActionsHistory = new List<UserAction>();
            _connectionsDictionary = new Dictionary<string, Connection>();
        }

        public void ChangeBIO(string bio)
        {
            ErrorCheck.EmptyCheck(bio, nameof(bio));
            ErrorCheck.BiggerCheck(bio.Length, MAX_BIO_LENGTH, nameof(bio));

            BIO = bio;

            UserAction userAction = new UserAction(TypeOfAction.ChangingBIO, bio);

            _userActionsHistory.Add(userAction);
        }

        public void UploadPost(Post post)
        {
            ErrorCheck.NullCheck(post, nameof(post));

            _posts.Add(post);

            UserAction userAction = new UserAction(TypeOfAction.UploadingPost, post);

            _userActionsHistory.Add(userAction);
        }

        public void DeletePost(Post post)
        {
            ErrorCheck.NullCheck(post, nameof(post));

            if (!_posts.Contains(post))
                throw new InvalidOperationException("You cannot delete post that you do not upload");

            _posts.Remove(post);

            UserAction userAction = new UserAction(TypeOfAction.DeletePost, post);

            _userActionsHistory.Add(userAction);
        }

        public void Commenting(Post post, Comment comment)
        {
            ErrorCheck.NullCheck(post, nameof(post));
            ErrorCheck.NullCheck(comment, nameof(comment));

            post.Commenting(comment);

            UserAction userAction = new UserAction(TypeOfAction.Commenting, post, comment);

            _userActionsHistory.Add(userAction);
        }

        public void DeleteComment(Post post, Comment comment)
        {
            ErrorCheck.NullCheck(post, nameof(post));
            ErrorCheck.NullCheck(comment, nameof(comment));

            post.DeleteComment(comment);

            UserAction userAction = new UserAction(TypeOfAction.DeleteComment, post, comment);

            _userActionsHistory.Add(userAction);
        }

        public void Like(Post post)
        {
            ErrorCheck.NullCheck(post, nameof(post));

            post.Like(this);

            UserAction userAction = new UserAction(TypeOfAction.Like, post);

            _userActionsHistory.Add(userAction);
        }

        public void Unlike(Post post)
        {
            ErrorCheck.NullCheck(post, nameof(post));

            post.Unlike(this);

            UserAction userAction = new UserAction(TypeOfAction.Unlike, post);

            _userActionsHistory.Add(userAction);
        }

        public void ConnectToOtherUser(User user)
        {
            ErrorCheck.NullCheck(user, nameof(user));

            Connection connection = new Connection(this, user);

            _connectionsDictionary.Add(connection.Id, connection);

            UserAction userAction = new UserAction(TypeOfAction.ConnectionToOtherUser, connection);

            _userActionsHistory.Add(userAction);
        }

        public void RemoveConnection(User user, Connection connection)
        {
            ErrorCheck.NullCheck(user, nameof(user));

            if (!_connectionsDictionary.ContainsKey(user.Id))
                throw new InvalidOperationException("There is no connection with this id");

            _connectionsDictionary[user.Id].RemoveConnection();
            _connectionsDictionary.Remove(user.Id);


            UserAction userAction = new UserAction(TypeOfAction.RemoveConnectionWithOtherUser, connection);

            _userActionsHistory.Add(userAction);
        }

        public void AddWorkplace(params UserWorkplace[] userWorkplaces)
        {
            ErrorCheck.NullCheck(userWorkplaces, nameof(userWorkplaces));

            foreach (UserWorkplace w in userWorkplaces)
            {
                ErrorCheck.NullCheck(w, nameof(w));

                _userWorkplaces.Add(w);
            }
        }

        public void UpgradeToPremium()
        {
            IsPremium = true;
        }

        public override string ToString()
        {
            return base.ToString() + $", Mail:{Mail}, Credit card({CreditCard}), BIO:{BIO}, Is premium:{IsPremium}"; 
        }
    }
}