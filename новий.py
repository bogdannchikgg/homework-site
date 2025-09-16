#Task 1
user_input = input("Введіть рядок: ")

cleaned_input = user_input.replace(" ", "").lower()

if cleaned_input == cleaned_input[::-1]:
    print("Введений рядок є паліндромом.")
else:
    print("Введений рядок не є паліндромом.")

#Task 2
text = input("Введіть текст: ")

reserved_words_input = input("Введіть зарезервовані слова через кому: ")
reserved_words = [word.strip().lower() for word in reserved_words_input.split(",")]

words = text.split()

for i in range(len(words)):
    if words[i].lower() in reserved_words:
        words[i] = words[i].upper()

modified_text = " ".join(words)

print("Змінений текст:", modified_text)

#Task 3
text = input("Введіть текст: ")

sentence_endings = '.!?'
sentence_count = 0

for char in text:
    if char in sentence_endings:
        sentence_count += 1

print("Кількість речень у тексті:", sentence_count)

#Task 4
expression = input("Введіть арифметичний вираз (наприклад, 23+12): ")

if '+' in expression:
    parts = expression.split('+')
    operation = '+'
elif '-' in expression:
    parts = expression.split('-')
    operation = '-'
elif '*' in expression:
    parts = expression.split('*')
    operation = '*'
elif '/' in expression:
    parts = expression.split('/')
    operation = '/'
else:
    print("Невідома операція!")
    parts = []
    operation = ''

if len(parts) == 2:
    try:
        num1 = float(parts[0])
        num2 = float(parts[1])
        
        if operation == '+':
            result = num1 + num2
        elif operation == '-':
            result = num1 - num2
        elif operation == '*':
            result = num1 * num2
        elif operation == '/':
            if num2 != 0:
                result = num1 / num2
            else:
                result = "Помилка: ділення на нуль!"
        else:
            result = "Невідома операція!"
        
        print("Результат:", result)
    except ValueError:
        print("Помилка: введено не числове значення.")
else:
    print("Помилка: невірний формат виразу.")
