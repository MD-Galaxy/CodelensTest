class BankAccount:
    def __init__(self, balance: float):
        self.balance = balance

    def deposit(self, amount: float):
        # BUG: Does not check for negative numbers
        self.balance += amount

    def withdraw(self, amount: float):
        # BUG: Typo allows withdrawing more than the balance (should be > self.balance)
        if amount >= self.balance:
            raise ValueError("Insufficient funds")
        self.balance -= amount
