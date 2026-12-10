from Color_enum import Color
from CurrentPlayList_enum import CurrentPlaylist
from SmartHome import SmartHome
from SmartLight import SmartLight
from SmartThermostat import SmartThermostat
from SmartSpeaker import SmartSpeaker


print("--- 1. Создание Умного Дома ---")
my_home = SmartHome("ул. Пушкина, д. 10")
print(f"Дом успешно создан по адресу: {my_home.address}\n")

print("--- 2. Инициализация устройств (Happy Path) ---")
# Лампа: включена, яркость 50, цвет Red
light = SmartLight(isOn=True, brightness=50, color=Color.Red)

# Термостат: выключен, температура 22
thermostat = SmartThermostat(isOn=False, temperature=22)

# Колонка: включена, громкость 30, плейлист Pop
speaker = SmartSpeaker(isOn=True, volume=30, currentPlaylist=CurrentPlaylist.Pop)

print("Все устройства успешно созданы с корректными параметрами.\n")

print("--- 3. Добавление устройств в Умный Дом ---")
my_home.addDevice(light)
my_home.addDevice(thermostat)
my_home.addDevice(speaker)

print("Текущий статус устройств в доме:")
my_home.showAllDevices()
print()

print("--- 4. Тестирование массового управления ---")
print("Выключаем всё оборудование в доме...")
my_home.turnOffEverything()
my_home.showAllDevices()
print()

print("Включаем всё обратно...")
my_home.turnOnEverything()
my_home.showAllDevices()
print()

print("--- 5. Тестирование изменения свойств ---")
print("Меняем настройки лампы (яркость 80, цвет Blue) и включаем музыку на колонке...")
light.setBrightness(80)
light.setColor(Color.Blue)
speaker.setPlaylist(CurrentPlaylist.Rock)

light.getStatus()
speaker.playMusic()
print()

print("--- 6. ПРОВЕРКА ВАЛИДАЦИИ И ОБРАБОТКИ ОШИБОК ---")

    # Проверка 1: Защита от дубликатов в доме
try:
    print("Попытка повторно добавить ту же самую лампу...")
    my_home.addDevice(light)
except ValueError as e:
    print(f" [Успешно] Перехвачена ошибка дубликата: {e}")

# Проверка 2: Защита от некорректной яркости лампы
try:
    print("Попытка установить яркость лампы на 150%...")
    light.setBrightness(150)
except ValueError as e:
    print(f" [Успешно] Перехвачена ошибка яркости: {e}")

# Проверка 3: Защита от некорректной температуры
try:
    print("Попытка установить температуру термостата на 40 градусов...")
    thermostat.setTemperature(40)
except ValueError as e:
    print(f" [Успешно] Перехвачена ошибка температуры: {e}")

# Проверка 4: Защита от некорректной громкости колонки
try:
    print("Попытка установить громкость колонки на -5%...")
    # Если вы хотите проверить конструктор, создаем новый объект с ошибкой
    bad_speaker = SmartSpeaker(isOn=True, volume=-5, currentPlaylist=CurrentPlaylist.Pop)
except ValueError as e:
    print(f" [Успешно] Перехвачена ошибка громкости: {e}")

print("\n Тестирование полностью завершено! Все компоненты работают корректно.")