import sys
from PySide6.QtWidgets import QApplication, QPushButton, QLineEdit, QTextEdit, QTextBrowser
from PySide6.QtGui import QIcon
from PySide6.QtCore import QFile
from PySide6.QtUiTools import QUiLoader


def main():
    app = QApplication(sys.argv)

    ui_file = QFile("untitled.ui")
    ui_file.open(QFile.OpenModeFlag.ReadOnly)
    loader = QUiLoader()
    window = loader.load(ui_file)
    ui_file.close()

    window.setWindowTitle("Messenger")
    window.setWindowIcon(QIcon("logo.png"))

    send_button = window.findChild(QPushButton)
    input_field = window.findChild(QLineEdit)
    chat_box = window.findChild(QTextEdit) or window.findChild(QTextBrowser)

    def send_message():
        text = input_field.text().strip()
        if text:
            chat_box.append(f"You: {text}")
            input_field.clear()

    send_button.clicked.connect(send_message)
    input_field.returnPressed.connect(send_message)

    window.show()
    sys.exit(app.exec())


if __name__ == "__main__":
    main()