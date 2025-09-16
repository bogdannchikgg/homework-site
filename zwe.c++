#include <iostream>
#include <vector>
#include <iterator>
#include <algorithm>
#include <functional>

template <typename It>
It max_element(It first, It last) {
    if (first == last) return last;
    It maxIt = first;
    for (++first; first != last; ++first) {
        if (*first > *maxIt) {
            maxIt = first;
        }
    }
    return maxIt;
}

template <typename T>
const T& clamp(const T& val, const T& low, const T& high) {
    return (val < low) ? low : (val > high) ? high : val;
}

template <typename It, typename T>
size_t count(It first, It last, const T& value) {
    size_t result = 0;
    for (; first != last; ++first) {
        if (*first == value) ++result;
    }
    return result;
}

template <typename It, typename Pred>
size_t count_if(It first, It last, Pred pred) {
    size_t result = 0;
    for (; first != last; ++first) {
        if (pred(*first)) ++result;
    }
    return result;
}

template <typename It, typename Pred>
bool all_of(It first, It last, Pred pred) {
    for (; first != last; ++first) {
        if (!pred(*first)) return false;
    }
    return true;
}

template <typename It, typename T>
T accumulate(It first, It last, T init) {
    for (; first != last; ++first) {
        init += *first;
    }
    return init;
}

template <typename It, typename T>
void iota(It first, It last, T value) {
    for (; first != last; ++first, ++value) {
        *first = value;
    }
}

template <typename It, typename T>
void replace(It first, It last, const T& oldValue, const T& newValue) {
    for (; first != last; ++first) {
        if (*first == oldValue) {
            *first = newValue;
        }
    }
}

int main() {
    std::vector<int> numbers = {3, -1, 4, -5, 2, -6, 7, -8};
    
    std::cout << "Максимальний елемент: " << *max_element(numbers.begin(), numbers.end()) << std::endl;
    
    int clamped = clamp(5, 1, 4);
    std::cout << "Clamp(5, 1, 4): " << clamped << std::endl;
    
    std::cout << "Кількість 4 у списку: " << count(numbers.begin(), numbers.end(), 4) << std::endl;
    
    std::cout << "Кількість додатних чисел: " << count_if(numbers.begin(), numbers.end(), [](int x) { return x > 0; }) << std::endl;
    
    bool allPositive = all_of(numbers.begin(), numbers.end(), [](int x) { return x > 0; });
    std::cout << "Чи всі числа додатні: " << (allPositive ? "Так" : "Ні") << std::endl;
    
    int sum = accumulate(numbers.begin(), numbers.end(), 0);
    std::cout << "Сума елементів: " << sum << std::endl;
    
    std::vector<int> sequence(5);
    iota(sequence.begin(), sequence.end(), 10);
    std::cout << "Заповнення iota з 10: ";
    for (int num : sequence) std::cout << num << " ";
    std::cout << std::endl;
    
    replace(numbers.begin(), numbers.end(), -1, 99);
    std::cout << "Після заміни -1 на 99: ";
    for (int num : numbers) std::cout << num << " ";
    std::cout << std::endl;
    
    return 0;
}
