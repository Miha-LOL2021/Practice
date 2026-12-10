import SmartDevice
from CurrentPlayList_enum import CurrentPlaylist

class SmartSpeaker(SmartDevice):
    def __init__(self, isOn, volume, currentPlaylist):
        super().__init__(isOn)
        name = "SmartSpeaker"

        if not (0 <= volume <= 100):
            raise ValueError("The volume level should be in the range from 0 to 100")

        self.volume = volume

        try:
            CurrentPlaylist(currentPlaylist)
            self.currentPlaylist = currentPlaylist
        except ValueError:
            raise ValueError(f"The Playlist {currentPlaylist} is not in the Playlist list")

    def setPlaylist(self, playlist):
        try:
            CurrentPlaylist(playlist)
            self.currentPlaylist = playlist
        except ValueError:
            raise ValueError(f"The Playlist {playlist} is not in the Playlist list")

    def playMusic(self):
        print(f"Playlist {self.currentPlaylist} is on, volume: {self.volume}%")

    def getStatus(self):
        if self.isOn:
            print(f"{self.name} is on. Playlist {self.currentPlaylist} is on, volume: {self.volume}%")
        else:
            print(f"{self.name} is of. Playlist {self.currentPlaylist} is on, volume: {self.volume}%")