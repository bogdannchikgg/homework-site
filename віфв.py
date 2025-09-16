def draw_triangle_k(n):
    for i in range(n):
        for j in range(n):
            if i + j >= n - 1:
                print('*', end='')
            else:
                print(' ', end='')
        print()

n = 5

print("\nк:")
draw_triangle_k(n)

def draw_triangle_a(n):
    for i in range(n):
        for j in range(n):
            if i <= j:
                print('*', end='')
            else:
                print(' ', end='')
        print()

print("\na:")
draw_triangle_a(n)

def draw_triangle_d(n):
    for i in range(n):
        for j in range(n):
            if (i + j >= n - 1 and i >= j) or (i + j <= n - 1 and i <= j):
                print('*', end='')
            else:
                print(' ', end='')
        print()

print("\nд:")
draw_triangle_d(n)

print("\nи:")

def draw_triangle_i(n):
    for i in range(n):
        for j in range(n):
            if i + j <= n - 1:
                print('*', end='')
            else:
                print(' ', end='')
        print()

draw_triangle_i(n)

print("б:")
def draw_triangle_b(n):
    for i in range(n):
        for j in range(n):
            if i >= j:
                print('*', end='')
            else:
                print(' ', end='')
        print()


draw_triangle_b(n)

def menu():
    while True:
        print("Виберіть фігуру для відображення:")
        print("1. Фігура а")
        print("2. Фігура б")
        print("3. Фігура и")
        print("4. Фігура д")
        print("5. Фігура к")
        
        choice = input("Введіть свій вибір (1-5): ")

        if choice == '1':
            size = int(input("Введіть розмір фігури: "))
            draw_triangle_a(size)
        elif choice == '2':
            size = int(input("Введіть розмір фігури: "))
            draw_triangle_b(size)
        elif choice == '3':
            size = int(input("Введіть розмір фігури: "))
            draw_triangle_i(size)
        elif choice == '4':
            size = int(input("Введіть розмір фігури: "))
            draw_triangle_d(size)
        elif choice == '5':
            size = int(input("Введіть розмір фігури: "))
            draw_triangle_k(size)
        else:
            print("Неправильний вибір. Будь ласка, введіть число від 1 до 5.")

if __name__ == "__main__":
    menu()

