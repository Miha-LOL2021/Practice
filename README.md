# Practice

Exercises I wrote while learning C#, Python and a bit of HTML/CSS/JS. They're not real projects, just practice, but I wanted them in one place so you can see how I write code.

## csharp

Most of these are .NET 10 console apps. Open the `.slnx` or `.csproj` and run, or use `dotnet run` in the folder.

- `OOP1` - library: books, subscribers (basic, student, disabled), borrowing, returns and fines.
- `OOP2` - parcel delivery: clients, members and VIP members, addresses, zones, regular and fast delivery.
- `OOP3` - hotel: rooms, guests, a minibar with drinks and snacks, check-in and check-out.
- `OOP4` - something like a social network: users, workplaces, posts, comments, likes, connections.
- `OOP5` - music service: users with different permissions (admin, premium, regular), songs, albums, playlists, login.
- `OOP6` - car importer: cars, cars on display, sold cars.
- `MovieShop` - a movie rental shop with DVD copies and clients.
- `Tirgul1` - a simple bank account.
- `Tirgul2` - a smart fridge that tracks items and their expiration dates.
- `Tirgul3` - prints the Fibonacci numbers up to the number you enter.
- `Tirgul4` - inheritance with animals: `Tirgul4-1` is the basic version, `Tirgul4-2` adds a cat, a dog and a menu (.NET Framework 4.7.2).

## python

- `Tirgul1` - smart home with lights, a speaker and a thermostat (the output text is in Russian).
- `Tirgul2` - a contact book in the console, saved to `contacts.json` (created on first save).
- `Tirgul3` - small Book and Library classes.
- `Tirgul4` - small tasks: Batman paying for the Batmobile in coins and bills, digits of a number, RSA, working with files.
- `Tirgul5` - a window made with PySide6 from a `.ui` file (`pip install PySide6`), and a socket chat client.

## web

Open the `.html` file in a browser.

- `Tirgul2` to `Tirgul6` - copying parts of real pages with HTML and CSS: a tweet button, styled buttons, a shop banner, a ticket card, profile cards.
- `Tirgul7` - rock paper scissors, the score is saved in localStorage.
- `Tirgul8` - compares the prices of two products.
- `Tirgul9` - typing into the page and a small price calculator.
- `Tirgul10` - small functions: reverse an array, min and max, count words.

## Known issues

- `python/Tirgul5/Socket.py` connects to an IP from my home network.
- In `web/Tirgul4` and `web/Tirgul5` the HTML links `styles.css` but the file is `Styles.css`, so on Linux or GitHub Pages the styles won't load.
