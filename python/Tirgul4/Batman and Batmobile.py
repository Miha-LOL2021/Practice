
def howMuchBatmanNeedToBuyABatmobile(haveFiveDollarCoins, haveTenDollarCoins, havefiftyDollarBills, priceOfBatmobile):
        try:
            needsFiftyDollarBills = 0
            needsTenDollarCoins = 0
            needsFiveDollarCoins = 0
            totalHowManyNeeds = priceOfBatmobile

            while (totalHowManyNeeds >= 50):
                totalHowManyNeeds -= 50
                needsFiftyDollarBills += 1

            if (needsFiftyDollarBills > havefiftyDollarBills):
                totalHowManyNeeds += needsFiftyDollarBills * 50
                needsFiftyDollarBills = 0

            while (totalHowManyNeeds >= 10):
                totalHowManyNeeds -= 10
                needsTenDollarCoins += 1

            if (needsTenDollarCoins > haveTenDollarCoins):
                totalHowManyNeeds += needsTenDollarCoins * 10
                needsTenDollarCoins = 0

            while (totalHowManyNeeds >= 1):
                totalHowManyNeeds -= 5
                needsFiveDollarCoins += 1

            if (needsFiveDollarCoins > haveFiveDollarCoins):
                totalHowManyNeeds += needsFiveDollarCoins * 5
                needsFiveDollarCoins = 0

            if (totalHowManyNeeds < 0):
                change = abs(totalHowManyNeeds)
            else:
                change = 0

            if(priceOfBatmobile == 0):
                print("Batman don't need any money because price is zero")

            elif(haveFiveDollarCoins * 5 + haveTenDollarCoins * 10 + havefiftyDollarBills * 50 > priceOfBatmobile):
                print(f"Batman needs {needsFiveDollarCoins} five dollar coins, {needsTenDollarCoins} ten dollar coins, {needsFiftyDollarBills} fifty dollar bills to buy the Batmobile. And he gets change of {change}")

            elif (haveFiveDollarCoins * 5 + haveTenDollarCoins * 10 + havefiftyDollarBills * 50 < priceOfBatmobile):
                print(f"Batman doesn't have enough money to buy a Batmobile. If he still wants to buy it, he needs {priceOfBatmobile - haveFiveDollarCoins * 5 - haveTenDollarCoins * 10 - havefiftyDollarBills * 50} dollars more")

            else:
                print(f"Batman needs {haveFiveDollarCoins} coins worth five, {haveTenDollarCoins} coins worth ten, {havefiftyDollarBills} banknote worth of fifty")

        except TypeError:
            print("You entered a string, please enter a number.")

howMuchBatmanNeedToBuyABatmobile( 100, 100, 100, 141)