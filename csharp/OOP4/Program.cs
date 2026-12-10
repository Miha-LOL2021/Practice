using System;

namespace OOP4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                CreditCard alexsCreditCard = new CreditCard("Alex");

                User alex = new User("Alex", "Grant", new DateTime(2005, 7, 14), Profession.SoftwareDeveloper,
                    "12345@mail.com", alexsCreditCard, new UserWorkplace("Google", new DateTime(2019, 1, 1), new DateTime(2023, 1, 1)),
                    new UserWorkplace("Intel", new DateTime(2023, 1, 1), new DateTime(2025, 12, 1)));

                Console.WriteLine(alex);
                Console.WriteLine();

                foreach (UserWorkplace userWorkplace in alex.UserWorkplaces)
                {
                    Console.WriteLine(userWorkplace);
                }

                CreditCard noamsCreditCard = new CreditCard("Noam");

                User noam = new User("Noam", "Cole", new DateTime(2008, 1, 1), Profession.DevOps,
               "abcdefg@mail.com", noamsCreditCard, new UserWorkplace("Google", new DateTime(2019, 1, 1), default));

                Console.WriteLine(noam);
                Console.WriteLine();

                foreach (UserWorkplace userWorkplace in noam.UserWorkplaces)
                {
                    Console.WriteLine(userWorkplace);
                }

                CreditCard bobsCreditCard = new CreditCard("Bob");

                User bob = new User("Bob", "David", new DateTime(2005, 7, 14), Profession.QA,
                    "12345@mail.com", bobsCreditCard, new UserWorkplace("Google", new DateTime(2015, 1, 1), new DateTime(2026, 1, 1)),
                    new UserWorkplace("Intel", new DateTime(2011, 1, 1), new DateTime(2025, 12, 1)));

                Console.WriteLine(bob);
                Console.WriteLine();

                foreach (UserWorkplace userWorkplace in bob.UserWorkplaces)
                {
                    Console.WriteLine(userWorkplace);
                }

                CreditCard davidsCreditCard = new CreditCard("David");

                User david = new User("David", "Gig", new DateTime(2008, 1, 1), Profession.Manager,
               "abcdefg@mail.com", davidsCreditCard, new UserWorkplace("Nvidia", new DateTime(2016, 1, 1), default));

                Console.WriteLine(david);
                Console.WriteLine();

                foreach (UserWorkplace userWorkplace in david.UserWorkplaces)
                {
                    Console.WriteLine(userWorkplace);
                }

                Connection connection = new Connection(alex, noam);
                Connection connection2 = new Connection(bob, david);

                alex.ConnectToOtherUser(noam);
                bob.ConnectToOtherUser(david);

                foreach (Connection c in Connection.Connections)
                {
                    Console.WriteLine(c);
                    Console.WriteLine();
                }

                connection.RemoveConnection();

                foreach (Connection c in Connection.Connections)
                {
                    Console.WriteLine(c);
                    Console.WriteLine();
                }

                alex.AddWorkplace(new UserWorkplace("Nvidia", new DateTime(2016, 1, 1), default));
                noam.AddWorkplace(new UserWorkplace("Nvidia", new DateTime(2015, 1, 1), new DateTime(2016, 1, 1)));
                bob.AddWorkplace(new UserWorkplace("Google", new DateTime(2015, 1, 1), new DateTime(2026, 1, 1)));
                david.AddWorkplace(new UserWorkplace("Nvidia", new DateTime(2016, 1, 1), default));

                alex.ChangeBIO("LOL");

                Console.WriteLine("Bio:" + alex.BIO);
                Console.WriteLine();
                Console.WriteLine();

                Image image = new Image();

                Post post = new Post("LOL, hahahhahahaha", image, alex);
                Post post2 = new Post("OMG", noam);

                Console.WriteLine(post);
                Console.WriteLine();
                Console.WriteLine();

                Console.WriteLine(post2);
                Console.WriteLine();
                Console.WriteLine();

                alex.UploadPost(post);
                noam.UploadPost(post);

                Comment comment = new Comment("hahahhaha", noam, new DateTime(2026, 11, 13));
                Comment comment2 = new Comment("haha", noam, new DateTime(2026, 11, 12));
                Comment comment3 = new Comment("hhhahahah", noam, new DateTime(2026, 11, 11));


                noam.Commenting(post, comment);
                noam.Commenting(post, comment2);
                noam.Commenting(post, comment3);

                Console.WriteLine("Comments:" + post.CountOfComment);
                Console.WriteLine();

                foreach (Comment c in post.Comments)
                {
                    Console.WriteLine("Comment: " + c + "\n");
                }

                Comment comment4 = new Comment("OMG", bob, new DateTime(2026, 11, 12));
                Comment comment5 = new Comment("lol", david, new DateTime(2026, 11, 14));

                bob.Commenting(post2, comment4);
                david.Commenting(post2, comment5);

                Console.WriteLine();
                Console.WriteLine();

                foreach (Comment c in post2.Comments)
                {
                    Console.WriteLine("Comment: " + c + "\n");
                }

                noam.Like(post);
                alex.Like(post);

                Console.WriteLine("Likes:" + post.CountOfLikes);
                Console.WriteLine();
                Console.WriteLine();

                alex.Unlike(post);

                try
                {
                    noam.Like(post);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"{ex.GetType()}: {ex.Message}");
                }

                Console.WriteLine();
                Console.WriteLine();

                Console.WriteLine("Likes:" + post.CountOfLikes);
                Console.WriteLine();
                Console.WriteLine();


                Console.WriteLine("Alex's action:");

                foreach (UserAction action in alex.UserActionsHistory)
                {
                    Console.WriteLine(action + "\n");
                }

                Console.WriteLine();
                Console.WriteLine();


                Console.WriteLine("Noam's action:");

                foreach (UserAction action in noam.UserActionsHistory)
                {
                    Console.WriteLine(action + "\n");
                }

                alex.UpgradeToPremium();

                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine(alex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.GetType()}: {ex.Message}");
            }
        }
    }
}
