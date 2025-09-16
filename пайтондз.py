def draw_triangle_a(n):
    for i in range(n):
        for j in range(n):
            if i >= j:
                print('*', end='')
            else:
                print(' ', end='')
        print()

def draw_triangle_b(n):
    for i in range(n):
        for j in range(n):
            if i + j >= n - 1:
                print('*', end='')
            else:
                print(' ', end='')
        print()

def draw_triangle_v(n):
    for i in range(n):
        for j in range(n):
            if i <= j:
                print('*', end='')
            else:
                print(' ', end='')
        print()

def draw_triangle_g(n):
    for i in range(n):
        for j in range(n):
            if i + j <= n - 1:
                print('*', end='')
            else:
                print(' ', end='')
        print()

def draw_triangle_d(n):
    for i in range(n):
        for j in range(n):
            if i + j <= n - 1 or i >= j:
                print('*', end='')
            else:
                print(' ', end='')
        print()

def draw_triangle_e(n):
    for i in range(n):
        for j in range(n):
            if (i + j >= n - 1 and i >= j) or (i + j <= n - 1 and i <= j):
                print('*', end='')
            else:
                print(' ', end='')
        print()

def draw_triangle_zh(n):
    for i in range(n):
        for j in range(n):
            if i == j:
                print('*', end='')
            else:
                print(' ', end='')
        print()

def draw_triangle_z(n):
    for i in range(n):
        for j in range(n):
            if i + j == n - 1:
                print('*', end='')
            else:
                print(' ', end='')
        print()

def draw_triangle_i(n):
    for i in range(n):
        for j in range(n):
            if i <= j:
                print('*', end='')
            else:
                print(' ', end='')
        print()

def draw_triangle_k(n):
    for i in range(n):
        for j in range(n):
            if i + j >= n - 1:
                print('*', end='')
            else:
                print(' ', end='')
        print()

n = 5
print("a:")
draw_triangle_a(n)
print("\nб:")
draw_triangle_b(n)
print("\nв:")
draw_triangle_v(n)
print("\nг:")
draw_triangle_g(n)
print("\nд:")
draw_triangle_d(n)
print("\nе:")
draw_triangle_e(n)
print("\nж:")
draw_triangle_zh(n)
print("\nз:")
draw_triangle_z(n)
print("\nи:")
draw_triangle_i(n)
print("\nк:")
draw_triangle_k(n)
