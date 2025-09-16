text = "папвап"

clearText = ""

for s in text:
     if not s.isspace():
         clearText += s

i = len(clearText) - 1
reversedText = ""

while i >= 0:
     reversedText += clearText[i]
     i -= 1

if reversedText == clearText:
     print(f"{text} - паліндром")
else:
    print(f"{text} - не паліндром")


text = input("Введіть текст: ")
clearText = text.replace(" ", "")
if clearText == clearText[::-1]:
    print(f"{text} - паліндром")
else:
    print(f"{text} - не паліндром")







text = input("Введіть текст: ")
words = input("Введіть список слів через пробіл: ").split()

for w in words:
    text = text.replace(w, w.upper())

print(text)