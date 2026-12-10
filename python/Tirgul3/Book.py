class Book:
    title = None
    author = None
    pages = None
    isBorrowed = False

    def __init__(self, title, author, pages):
        self.title = title
        self.author = author
        self.pages = pages

    def __str__(self):
        return f"Title is {self.title}, name of author is {self.author}, pages number is {self.pages}"

    def borrowBook(self):
        if(self.isborrowed == False):
            self.isborrowed = True

            print(f"Book {self.title} has been successfully published")
        else:
            print(f"The book {self.title} is already taken")

    def returnBook(self):
        if(self.isBorrowed == True):
            self.isBorrowed = False

            print(f"The book {self.title} has been returned")
        else:
            print(f"The book {self.title} was not issued")