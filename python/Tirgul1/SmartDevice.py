class SmartDevice:
    def __init__(self, isOn):
        self.isOn = isOn

    def turnOn(self):
        self.isOn = True

    def turnOf(self):
        self.isOn = False

    def getStatus(self):
        if self.isOn:
            print(f"{self.name} is on")
        else:
            print(f"{self.name} is of")