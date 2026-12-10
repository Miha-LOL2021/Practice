from SmartDevice import SmartDevice

class SmartHome:
    def __init__(self, address):
        self.address = address
        self.devices = []

    def addDevice(self, device):
        if device in self.devices:
            raise ValueError(f"Device '{device.name}' is already added to this home")

        self.devices.append(device)

    def showAllDevices(self):
        for i in self.devices:
            i.getStatus()

    def turnOffEverything(self):
        for i in self.devices:
            i.turnOf()

    def turnOnEverything(self):
        for i in self.devices:
            i.turnOn()