#include <iostream>
#include <vector>
#include <map>
#include <fstream>
#include <algorithm>
#include <ctime>

using namespace std;

struct Transaction {
    string category;
    double amount;
    time_t date;
};

struct Wallet {
    string name;
    double balance;
    vector<Transaction> expenses;
};

vector<Wallet> wallets;

void addWallet(const string& name, double balance) {
    wallets.push_back({name, balance, {}});
}

void deposit(const string& walletName, double amount) {
    for (auto& wallet : wallets) {
        if (wallet.name == walletName) {
            wallet.balance += amount;
            cout << "Поповнено " << walletName << " на " << amount << "\n";
            return;
        }
    }
    cout << "Гаманець не знайдено!\n";
}

void addExpense(const string& walletName, const string& category, double amount) {
    for (auto& wallet : wallets) {
        if (wallet.name == walletName) {
            if (wallet.balance >= amount) {
                wallet.balance -= amount;
                wallet.expenses.push_back({category, amount, time(0)});
                cout << "Витрати додано!\n";
            } else {
                cout << "Недостатньо коштів!\n";
            }
            return;
        }
    }
    cout << "Гаманець не знайдено!\n";
}

time_t getTimeOffset(int days) {
    return time(0) - days * 86400;
}

vector<Transaction> filterExpenses(int days) {
    vector<Transaction> result;
    time_t since = getTimeOffset(days);
    for (const auto& wallet : wallets) {
        for (const auto& exp : wallet.expenses) {
            if (exp.date >= since) {
                result.push_back(exp);
            }
        }
    }
    return result;
}

void generateReport(int days, const string& filename) {
    vector<Transaction> expenses = filterExpenses(days);
    map<string, double> categoryTotals;
    double total = 0;

    for (const auto& exp : expenses) {
        categoryTotals[exp.category] += exp.amount;
        total += exp.amount;
    }

    ofstream file(filename);
    file << "Звіт за " << days << " днів:\n";
    for (const auto& pair : categoryTotals) {
        file << pair.first << ": " << pair.second << "\n";
    }
    file << "Загальні витрати: " << total << "\n";
    file.close();
    cout << "Звіт збережено у " << filename << "\n";
}

void topExpenses(int days, const string& filename) {
    vector<Transaction> expenses = filterExpenses(days);
    sort(expenses.begin(), expenses.end(), [](Transaction a, Transaction b) { return a.amount > b.amount; });
    
    ofstream file(filename);
    file << "ТОП-3 витрати за " << days << " днів:\n";
    for (int i = 0; i < min(3, (int)expenses.size()); i++) {
        file << expenses[i].category << ": " << expenses[i].amount << "\n";
    }
    file.close();
    cout << "Рейтинг витрат збережено у " << filename << "\n";
}

void topCategories(int days, const string& filename) {
    vector<Transaction> expenses = filterExpenses(days);
    map<string, double> categoryTotals;
    for (const auto& exp : expenses) {
        categoryTotals[exp.category] += exp.amount;
    }
    
    vector<pair<string, double>> sortedCategories(categoryTotals.begin(), categoryTotals.end());
    sort(sortedCategories.begin(), sortedCategories.end(), [](pair<string, double> a, pair<string, double> b) { return a.second > b.second; });
    
    ofstream file(filename);
    file << "ТОП-3 категорії за " << days << " днів:\n";
    for (int i = 0; i < min(3, (int)sortedCategories.size()); i++) {
        file << sortedCategories[i].first << ": " << sortedCategories[i].second << "\n";
    }
    file.close();
    cout << "Рейтинг категорій збережено у " << filename << "\n";
}

int main() {
    addWallet("Гаманець", 1000);
    addWallet("Картка", 5000);
    deposit("Гаманець", 500);
    addExpense("Гаманець", "Їжа", 200);
    addExpense("Гаманець", "Розваги", 150);
    addExpense("Картка", "Транспорт", 300);
    
    generateReport(7, "report_week.txt");
    generateReport(30, "report_month.txt");
    topExpenses(7, "top_expenses_week.txt");
    topExpenses(30, "top_expenses_month.txt");
    topCategories(7, "top_categories_week.txt");
    topCategories(30, "top_categories_month.txt");
    
    return 0;
}
