from Book import Book

from Library import Library

my_library = Library()

book1 = Book("Мастер и Маргарита", "Михаил Булгаков", 480)
book2 = Book("1984", "Джордж Оруэлл", 320)

my_library.addBook(book1)
my_library.addBook(book2)

my_library.showAvailableBooks()
