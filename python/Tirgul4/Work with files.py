import os

def mergefile():
    try:
        print("Enter the path to the first file, after this press 'Enter' and enter the path to the second file")

        file_1 = open(f'{input()}','r')

        firstFile = file_1.read()

        file_1.close()


        file_2 = open(f'{input()}','r')

        secondFile = file_2.read()

        file_2.close()


        file_3 = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'merged.txt'), 'w+')

        file_3.write(firstFile + secondFile)
        file_3.seek(0)

        thirdFile = file_3.read()

        file_3.close()


        print(thirdFile)

    except FileNotFoundError:
        print("File not found")

def word_counter():
    try:
        print("Enter the path to the file")

        counter = 0

        file = open(f'{input()}', 'r')

        data = file.read()

        charData = list(data)

        for i in charData:
            counter += 1

        print(counter)

        file.close()

    except FileNotFoundError:
        print("File not found")

word_counter()