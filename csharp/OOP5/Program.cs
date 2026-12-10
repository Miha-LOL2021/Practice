using System;
using System.Collections.Generic;

namespace OOP5
{
    internal class Program
    {
        private const int SONGS_TO_LISTEN = 12;
        private const int REGULAR_FAVORITE_LIMIT = 10;

        static void Main(string[] args)
        {
            DemoValidation();
            DemoLoginAndPermissions();
            DemoStage4();
        }

        // ---------- Stage 1: validation ----------

        private static void DemoValidation()
        {
            Title("STAGE 1: VALIDATION");

            Try("Create song with empty name", () => new Song("", new Composer("Lemon", "Demon", new DateTime(2003, 1, 1)), 240, Category.Electronic));
            Try("Create song with null creator", () => new Song("Fine", null, 240, Category.Electronic));
            Try("Create creator with age over 120", () => new Composer("Lemon", "Demon", new DateTime(1895, 1, 1)));
            Try("Create creator with birth date in the future", () => new Composer("Lemon", "Demon", new DateTime(2100, 1, 1)));
            Try("Create song with negative length", () => new Song("Fine", new Composer("Lemon", "Demon", new DateTime(2003, 1, 1)), -156, Category.Electronic));
            Try("Create song with too long length", () => new Song("Fine", new Composer("Lemon", "Demon", new DateTime(2003, 1, 1)), 10000, Category.Electronic));
        }

        // ---------- Stages 2-3: login and account types ----------

        private static void DemoLoginAndPermissions()
        {
            Title("STAGE 2: LOGIN");

            Song fine = new Song("Fine", new Composer("Lemon", "Demon", new DateTime(2003, 1, 1)), 90, Category.Electronic);

            Albom albom = new Albom("POP",
                new Song("Paranoia", new Artist("DJ", "Loop", new DateTime(2005, 1, 5)), 130, Category.HipHop),
                new Song("LOL", new Artist("MJ", "Kline", new DateTime(2003, 5, 2)), 50, Category.Pop));

            AdminUser admin = new AdminUser("Alex", "Grant", new DateTime(2005, 7, 14), "1234@mail.com", "12345678");
            PremiumUser premium = new PremiumUser("Noam", "Cole", new DateTime(2008, 3, 23), "abc@mail.com", "87654321");
            RegularUser regular = new RegularUser("Bob", "David", new DateTime(2006, 6, 12), "4321@mail.com", "abcdefg");

            Try("Login with wrong mail", () => admin.Login("1234", "12345678"));
            Try("Login with wrong password", () => admin.Login("1234@mail.com", "1234"));
            Try("Choose playlist without login", () => admin.ChoosePlaylist(albom));

            admin.Login("1234@mail.com", "12345678");
            Console.WriteLine("Login with correct mail and password -> IsLogin: " + admin.IsLogin);

            Title("STAGE 2: ACCOUNT TYPES");

            Console.WriteLine("Admin adds and deletes a song (allowed, no error expected):");
            admin.AddSong(fine);
            admin.DeleteSong(fine);
            Console.WriteLine("done");
            Console.WriteLine();

            premium.Login("abc@mail.com", "87654321");

            Try("Premium: add song to system", () => premium.AddSong(fine));
            Try("Premium: play without choosing a playlist", () => premium.Play());

            premium.ChoosePlaylist(albom);

            Try("Premium: next song before play", () => premium.NextSong());

            Console.WriteLine("Premium plays, goes next, then previous (allowed):");
            premium.Play();
            Console.WriteLine("  play     -> " + premium.CurrentSong.Name);
            premium.NextSong();
            Console.WriteLine("  next     -> " + premium.CurrentSong.Name);
            premium.PreviousSong();
            Console.WriteLine("  previous -> " + premium.CurrentSong.Name);
            Console.WriteLine();

            regular.Login("4321@mail.com", "abcdefg");
            regular.ChoosePlaylist(albom);
            regular.Play();

            Try("Regular: previous song", () => regular.PreviousSong());
            Try("Regular: add song to system", () => regular.AddSong(fine));
            Try("Regular: delete song from system", () => regular.DeleteSong(fine));
        }

        // ---------- Stage 4: categories, history, favorites limit, summary ----------

        private static void DemoStage4()
        {
            Title("STAGE 4: 15 SONGS, DIFFERENT CATEGORIES AND ARTISTS");

            Artist rita = new Artist("Rita", "Stone", new DateTime(1990, 3, 14));
            Artist max = new Artist("Max", "Flow", new DateTime(1995, 7, 2));
            Artist neo = new Artist("Neo", "Pulse", new DateTime(1988, 11, 20));
            Artist jay = new Artist("Jay", "Blue", new DateTime(1975, 5, 9));
            Artist lia = new Artist("Lia", "Star", new DateTime(2000, 1, 30));
            Composer leo = new Composer("Leo", "Strings", new DateTime(1960, 9, 1));

            List<Song> songs = new List<Song>
            {
                new Song("Stone Heart", rita, 215, Category.Rock),
                new Song("Fast Lane", max, 187, Category.HipHop),
                new Song("Thunder Road", rita, 242, Category.Rock),
                new Song("Night Circuit", neo, 301, Category.Electronic),
                new Song("Street Lights", max, 174, Category.HipHop),
                new Song("Broken Strings", rita, 228, Category.Rock),
                new Song("Blue Morning", jay, 355, Category.Jazz),
                new Song("Neon Rain", neo, 266, Category.Electronic),
                new Song("Last Verse", max, 199, Category.HipHop),
                new Song("Wild Fire", rita, 251, Category.Rock),
                new Song("Summer Kiss", lia, 183, Category.Pop),
                new Song("Sonata in D", leo, 420, Category.Classical),
                new Song("Candy Sky", lia, 176, Category.Pop),
                new Song("Dance Alone", lia, 192, Category.Pop),
                new Song("Smoke and Sax", jay, 310, Category.Jazz)
            };

            for (int i = 0; i < songs.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + songs[i].Name + " | " + songs[i].Category + " | " + songs[i].Creator.FullName);
            }

            RegularUser dana = new RegularUser("Dana", "Levi", new DateTime(2004, 4, 18), "dana@mail.com", "dana1234");
            dana.Login("dana@mail.com", "dana1234");

            Title("STAGE 3: ALBUM HISTORY (5 albums chosen, summary must show the last 4)");

            for (int i = 0; i < 5; i++)
            {
                Albom albom = new Albom("Album " + (i + 1), songs[i * 3], songs[i * 3 + 1], songs[i * 3 + 2]);

                dana.ChoosePlaylist(albom);

                Console.WriteLine("chosen: " + albom.Name);
            }

            Title("STAGE 4: REGULAR LISTENS TO " + SONGS_TO_LISTEN + " SONGS AND MARKS FAVORITES (limit " + REGULAR_FAVORITE_LIMIT + ")");

            dana.ChoosePlaylist(songs);

            for (int i = 1; i <= SONGS_TO_LISTEN; i++)
            {
                if (i == 1)
                    dana.Play();
                else
                    dana.NextSong();

                Console.WriteLine(i + ". played: " + dana.CurrentSong.Name);

                if (i <= REGULAR_FAVORITE_LIMIT)
                    dana.AddToFavorite();

                if (i == REGULAR_FAVORITE_LIMIT + 1)
                    Try("   Regular marks favorite number " + i, () => dana.AddToFavorite());
            }

            Console.WriteLine();
            Console.WriteLine("Songs in history:  " + dana.SongsHistory.Count + "   (expected " + SONGS_TO_LISTEN + ")");
            Console.WriteLine("Favorite songs:    " + dana.FavoriteSongs.Count + "   (expected " + REGULAR_FAVORITE_LIMIT + ")");

            Title("STAGE 4: UPGRADE REGULAR TO PREMIUM");

            // TODO (TZ, stage 4): upgrade dana to Premium and show that she can now add favorite number 11.
            // There is no upgrade mechanism in the classes yet, so this requirement is not demonstrated.
            Console.WriteLine("NOT IMPLEMENTED YET: there is no way to upgrade a RegularUser to Premium.");

            Title("STAGE 3 + 4: SUMMARY");

            Console.WriteLine("EXPECTED:");
            Console.WriteLine("  10 last songs:   from 'Sonata in D' (12th played) back to 'Thunder Road' (3rd played)");
            Console.WriteLine("  4 last albums:   Album 5, Album 4, Album 3, Album 2");
            Console.WriteLine("  top categories:  Rock (4 plays), HipHop (3 plays)");
            Console.WriteLine("  top creators:    Rita Stone (4), Max Flow (3), Neo Pulse (2)");
            Console.WriteLine();
            Console.WriteLine("ACTUAL:");

            dana.ShowHistory();
        }

        // ---------- helpers ----------

        private static void Title(string title)
        {
            Console.WriteLine();
            Console.WriteLine("=== " + title + " ===");
            Console.WriteLine();
        }

        private static void Try(string title, Action action)
        {
            Console.Write(title + " -> ");

            try
            {
                action();
                Console.WriteLine("NO ERROR");
            }
            catch (Exception ex)
            {
                Console.WriteLine("expected error: " + ex.GetType().Name + ": " + ex.Message);
            }
        }
    }
}
