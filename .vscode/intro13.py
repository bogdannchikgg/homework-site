#task1
number1 = float(input("Введіть перше число: "))
number2 = float(input("Введіть друге число: "))
number3 = float(input("Введіть третє число: "))

sum_result = number1 + number2 + number3
dob_result = number1 * number2 * number3

print("Сума чисел: ",sum_result)
print("Добуток чисел: ",dob_result)

#task2
salary = float(input("Введіть зарплату за місяць: "))
credit_payment = float(input("Введіть суму місячного платежу за кредитом: "))
debt = float(input("Введіть заборгованість за комунальні послуги: "))

total_payments = credit_payment + debt
remaining = salary - total_payments

print("Сума яка залишиться у вас після всіх виплат: ",remaining)

#task3
diagonal1 = float(input("Введіть першу діагональ ромба: "))
diagonal2 = float(input("Введіть другу діагональ ромба: "))

площа = (diagonal1 * diagonal2) / 2

print("Площа ромба = ",площа)

#task4
digit1 = input("Введіть першу цифру: ")
digit2 = input("Введіть другу цифру: ")
digit3 = input("Введіть третю цифру: ")

combined_number_str = digit1 + digit2 + digit3

combined_number = int(combined_number_str)

print("Сформоване число: ",combined_number)

#task5
digit = input("Введіть чотирьохзначне число: ")
if len(digit) != 4 or not digit.isdigit():
    print("Error 404")
else:
    digit1 = int(digit[0])
    digit2 = int(digit[1])
    digit3 = int(digit[2])
    digit4 = int(digit[3])

dob = digit1 * digit2 * digit3 * digit4

print("Добуток цифр числа", digit, "дорівнює:", dob)

#task6
meters = float(input("Введіть кількість метрів: "))

centimeters = meters * 100  
decimeters = meters * 10    
millimeters = meters * 1000 
miles = meters * 0.000621371 

print(meters, "метрів = ", centimeters, "сантиметрів")
print(meters, "метрів = ", decimeters, "дециметрів")
print(meters, "метрів = ", millimeters, "міліметрів")
print(meters, "метрів = ", miles, "миль")

#task7
base = float(input("Введіть розмір основи трикутника: "))
height = float(input("Введіть розмір висоти трикутника: "))

area = 0.5 * base * height

print("Площа трикутника: ", area)

#task8
num = input("Введіть чотиризначне число: ")
reversed_num = num[::-1]

print("Результат:", reversed_num)