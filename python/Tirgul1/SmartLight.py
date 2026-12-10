import SmartDevice
import Color_enum
from Color_enum import Color

class SmartLight(SmartDevice):
    def __init__(self, isOn, brightness, color):
            super().__init__(isOn)
            name = "SmartLight"

            if not(1 <= brightness <= 100):
                raise ValueError("The brightness level should be in the range from 1 to 100")

            self.brightness = brightness

            try:
                Color(color)
                self.color = color
            except ValueError:
                raise ValueError(f"The color {color} is not in the color list")

    def setBrightness(self, level):
        if not (1 <= level <= 100):
            raise ValueError("The brightness level should be in the range from 1 to 100")

        self.brightness = level

    def setColor(self, color):
        try:
            self.color = color.color
        except AttributeError:
            raise ValueError(f"The color {color} is not in the color list")

    def getStatus(self):
        if self.isOn:
            print(f"{self.name} is on. The brightness of the light is {self.brightness} and the color of light the is {self.color}")
        else:
            print(f"{self.name} is of. The brightness of the light is {self.brightness} and the color of light the is {self.color}")