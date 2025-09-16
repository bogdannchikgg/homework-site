#1
import random

array = [[random.randint(-100, 100) for _ in range(10)] for _ in range(10)]

even_numbers = []
negative_numbers = []
prime_numbers = []

def is_prime(n):
    if n <= 1:
        return False
    for i in range(2, int(n**0.5) + 1):
        if n % i == 0:
            return False
    return True

for row in array:
    for num in row:
        if num % 2 == 0:
            even_numbers.append(num)
        if num < 0:
            negative_numbers.append(num)
        if is_prime(num):
            prime_numbers.append(num)

print("Парні числа:", even_numbers)
print("Від'ємні числа:", negative_numbers)
print("Прості числа:", prime_numbers)


#2
import random

secret_number = random.randint(1, 100)
attempts = 0

while True:
    guess = int(input("Введіть число (або 0 для виходу): "))
    if guess == 0:
        print("Гру завершено.")
        break
    attempts += 1
    if guess < secret_number:
        print("Загадане число більше.")
    elif guess > secret_number:
        print("Загадане число менше.")
    else:
        print(f"Ви вгадали число {secret_number} за {attempts} спроб!")
        break


low = 1
high = 100
attempts = 0

#3
print("Загадайте число від 1 до 100.")

while True:
    attempts += 1
    guess = (low + high) // 2
    print(f"Комп'ютер думає, що це {guess}.")
    response = input("Ваше число більше (>), менше (<) чи це воно (=)? ")

    if response == "=":
        print(f"Комп'ютер вгадав число {guess} за {attempts} спроб!")
        break
    elif response == ">":
        low = guess + 1
    elif response == "<":
        high = guess - 1


#4
import random

options = ["камінь", "ножиці", "папір"]
user_score = 0
computer_score = 0

while user_score < 5 and computer_score < 5:
    user_choice = input("Виберіть: камінь, ножиці або папір: ").lower()
    computer_choice = random.choice(options)
    print(f"Комп'ютер обрав: {computer_choice}")

    if user_choice == computer_choice:
        print("Нічия!")
    elif (user_choice == "камінь" and computer_choice == "ножиці") or \
         (user_choice == "ножиці" and computer_choice == "папір") or \
         (user_choice == "папір" and computer_choice == "камінь"):
        print("Ви перемогли!")
        user_score += 1
    else:
        print("Комп'ютер переміг!")
        computer_score += 1

print(f"Гра завершена! Рахунок - Ви: {user_score}, Комп'ютер: {computer_score}")
if user_score == 5:
    print("Ви переможець!")
else:
    print("Комп'ютер переможець!")