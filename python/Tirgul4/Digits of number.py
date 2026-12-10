print("Enter your number")

sum = 0

number = input()

digits = list(number)

if number.isdigit():
    print(f"the number is {number}\nThe digits of the number are")

    for i in digits:
        print(i)

        sum += int(i)

    print(f"The sum of digits is {sum}")
else:
    print("please enter a number not a string, and number need to be positive and integer")
