Practice

My exercises in C#, Python and HTML/CSS/JS. Every folder is a separate small program, and most of them are about one topic I was learning at the time: classes, inheritance, exceptions, files, a bit of networking and a bit of web.

The C# part is the biggest. Most of it is .NET 10 console apps, you open the .slnx or .csproj in Visual Studio and run it, or run dotnet run inside the folder.

OOP1 to OOP6 are larger exercises where I model some system with classes. OOP1 is a library with books and three kinds of subscribers (basic, student and disabled), with borrowing, returns and fines. OOP2 is parcel delivery: clients, members and VIP members, addresses split into zones, and regular and fast delivery. OOP3 is a hotel with rooms, guests, a minibar with drinks and snacks, and check-in and check-out. OOP4 is something like a social network with users, workplaces, posts, comments, likes and connections between people. OOP5 is a music service where users have different permissions (admin, premium and regular) and there are songs, albums, playlists and a login. OOP6 is a car importer that keeps cars, cars on display and sold cars. In OOP1, OOP2 and OOP5 I also wrote my own exceptions, for example for a book or a subscriber that already exists.

MovieShop is a movie rental shop: every DVD copy points to a movie and has its own price per day, and clients borrow and return copies.

The smaller C# folders are shorter exercises. Tirgul1 is a simple bank account, Tirgul2 is a smart fridge that tracks items and their expiration dates, and Tirgul3 prints the Fibonacci numbers up to the number you enter. Tirgul4 is inheritance with animals: Tirgul4-1 is the basic version and Tirgul4-2 adds a cat, a dog and a menu. That one is .NET Framework 4.7.2, so it only runs on Windows.

The Python folders run with plain python, nothing to install except in Tirgul5. Tirgul1 is a smart home with lights, a speaker and a thermostat, and its output text is in Russian. Tirgul2 is a contact book in the console that saves to contacts.json, the file is created on the first save. Tirgul3 is small Book and Library classes. Tirgul4 is a few small tasks: Batman paying for the Batmobile in coins and bills, getting the digits of a number, a simple RSA, and merging and counting words in text files. Tirgul5 is a window made with PySide6 from a .ui file (it needs pip install PySide6) and a socket chat client.

The web folders are opened straight in the browser, no server needed. In Tirgul2 to Tirgul6 I copied parts of real pages with HTML and CSS: a tweet button, styled buttons, a shop banner, a ticket card and profile cards. Tirgul7 to Tirgul10 have JavaScript. Tirgul7 is rock paper scissors that keeps the score in localStorage, Tirgul8 compares the prices of two products, Tirgul9 is typing into the page and a small price calculator, and Tirgul10 is small functions like reversing an array, finding the min and max and counting words.

One thing to know before running: python/Tirgul5/Socket.py connects to a fixed IP from my home network, so change it to your own server first.
