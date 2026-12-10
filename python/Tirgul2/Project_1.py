import os
import json

counter = 1

FILE_NAME = "contacts.json"

if os.path.exists(FILE_NAME):
    with open(FILE_NAME, "r", encoding="utf-8") as file:
        contacts = json.load(file)
else:
    contacts = {}

def clearConsole():
    for _ in range(25):
        print()

while(True):
    clearConsole()

    print("1. Add contact\n2. find contact\n3. Show all contacts\n4. Delete contact\n5. Exist\n\nWrite a number and press 'Enter'")

    inputNumber = input()

    try:
        inputNumber = int(inputNumber)
        match inputNumber:
            case 1:
                clearConsole()
                print("Write name and press enter, after write phone number and press 'Enter'")

                inputName = input()
                inputPhoneNumber = input()

                int(inputPhoneNumber)

                if(len(inputPhoneNumber) == 10):
                    contacts[inputName] = inputPhoneNumber
                else:
                    clearConsole()
                    print("Invalid phone number, the number must consist of 10 digits. Press 'Enter' to try again")
                    input()
            case 2:
                clearConsole()
                print("Write the name of the person whose phone number you want to find.")

                inputName = input()

                try:
                    clearConsole()
                    print(f"Phone number of person with a name {inputName} is {contacts[inputName]}. Press 'Enter' to return to the menu")
                    input()

                except KeyError:
                    clearConsole()
                    print(f"Name {inputName} is not on the list. Press 'Enter' to return to the menu")
                    input()
            case 3:
                clearConsole()
                counter = 1

                if (len(contacts) == 0):
                    print("You don't write any contact")
                else:
                    for name in contacts:
                        print(f"Contact number {counter}. Name: {name}. Phone number {contacts[name]}")

                        counter += 1

                print("\nPress 'Enter' to return to the menu")
                input()
            case 4:
                clearConsole()
                if (len(contacts) == 0):
                    print("You don't write any contact")
                    print("\nPress 'Enter' to return to the menu")
                    input()
                else:
                    print("Write the name of the person you want to remove from the list")

                    inputName = input()

                    try:
                        del contacts[inputName]

                        clearConsole()
                        print(f"{inputName} was deleted. Press 'Enter' to return to the menu")
                        input()
                    except KeyError:
                        clearConsole()
                        print(f"Name {inputName} is not on the list. Press 'Enter' to return to the menu")
                        input()

            case 5:
                with open(FILE_NAME, "w", encoding="utf-8") as file:
                    json.dump(contacts, file, indent=4, ensure_ascii=False)

                clearConsole()
                print("All contacts saved successfully")
                break
            case 67:
                clearConsole()

                print("Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 Six-seven 67 \n" * 10000)
                print("Congratulations, you found an Easter egg. Press 'Enter' to return to the menu")
                input()

                clearConsole()
            case n if n > 5 or n < 1:
                clearConsole()
                print("Please enter a number from 1 to 5. Press 'Enter' to return to the menu")
                input()

    except ValueError:
        clearConsole()
        print("Please write a number, not a string. Press 'Enter' to return to the menu")
        input()


