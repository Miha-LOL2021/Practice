class Library:
    books = []
    counter = 1

    def addBook(self, book):
        self.books.append(book)

    def showAvailableBooks(self):
        if(len(self.books) != 0):
            counter = 1

            for i in self.books:
                if(i.isBorrowed == False):
                    print(f"Book number {counter}: {i}")
                else:
                    print(f"Book number {counter}: is already taken")
                counter += 1
        else:
            print("There are no books available in the library.")
