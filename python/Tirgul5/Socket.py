#Client Side Code
import socket
import threading
import os

def receive():
    while True:
        message = sock.recv(1024).decode()
        print(message)

def send():
    name = input("Enter your username: ")
    os.system("cls")
    input("Press 'Enter' to start communicate")
    os.system("cls")
    while True:
        userInput = input("Enter text: ")
        userInput = name + ": " + userInput
        sock.send(userInput.encode())

sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
sock.connect(("192.168.1.117", 8080))


thread = threading.Thread(target=receive)
thread2 = threading.Thread(target=send)


thread.start()
thread2.start()