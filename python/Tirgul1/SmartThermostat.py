import SmartDevice

class SmartThermostat(SmartDevice):
    def __init__(self, isOn, temperature):
        super().__init__(isOn)
        name = "SmartThermostat"


        if not (16 <= temperature <= 30):
            raise ValueError("The temperature should be between 16 and 30 degrees")

        self.temperature = temperature

    def setTemperature(self, temperature):
        if not (16 <= temperature <= 30):
            raise ValueError("The temperature should be between 16 and 30 degrees")

        self.temperature = temperature

    def getStatus(self):
        if self.isOn:
            print(f"{self.name} is on. The temperature is {self.temperature}")
        else:
            print(f"{self.name} is of. The temperature is {self.temperature}")