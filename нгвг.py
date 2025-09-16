#Task 1
import random

def is_prime(n):
    if n <= 1:
        return False
    for i in range(2, n):
        if n % i == 0:
            return False
    return True

array = []
for i in range(10):
    row = []
    for j in range(10):
        row.append(random.randint(-100, 100))
    array.append(row)

even_numbers = []
negative_numbers = []
prime_numbers = []

for row in array:
    for num in row:
        if num % 2 == 0:
            even_numbers.append(num)
        if num < 0:
            negative_numbers.append(num)
        if num > 1 and is_prime(num):
            prime_numbers.append(num)

print("Двовимірний масив 10х10:")
for row in array:
    print(row)

print("\nПарні числа:")
print(even_numbers)

print("\nВід'ємні числа:")
print(negative_numbers)

print("\nПрості числа:")
print(prime_numbers)

#Task 2
import random

secret_number = random.randint(1, 100)

attempts = 0

print("Загадано число від 1 до 100. Спробуйте вгадати його!")
print("Введіть 0, щоб завершити гру.")

while True:
    guess = int(input("Ваше число: "))
    
    if guess == 0:
        print("Гра завершена.")
        break

    attempts += 1
    if guess < secret_number:
        print("Загадане число більше.")
    elif guess > secret_number:
        print("Загадане число менше.")
    else:
        print(f"Вітаю! Ви вгадали число {secret_number} за {attempts} спроб.")
        break

if guess != 0:
    print(f"Кількість спроб: {attempts}")

#Task 3
