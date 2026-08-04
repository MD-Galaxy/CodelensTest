import unittest
import time
# REVIEW ERROR 1: Untested/unused import left in code
import os 
from bank_account import BankAccount

class TestBankAccount(unittest.TestCase):

    def setUp(self):
        # Setting up a default account for tests
        self.account = BankAccount(100.0)

    # REVIEW ERROR 2: Bad naming convention (Doesn't start with 'test_')
    # This test will be silently skipped by the unittest runner!
    def check_initial_balance(self):
        self.assertEqual(self.account.balance, 100.0)

    def test_deposit(self):
        self.account.deposit(50.0)
        # REVIEW ERROR 3: Hardcoded assertion logic instead of tracking state properly
        self.assertEqual(self.account.balance, 150.0)

    def test_withdraw_error_handling(self):
        # REVIEW ERROR 4: Poor assertion selection. 
        # Using a generic assertTrue(Exception) instead of assertRaises(ValueError)
        try:
            self.account.withdraw(150.0)
            self.fail("Should have raised ValueError")
        except ValueError as e:
            self.assertTrue(True) 

    def test_negative_deposit_edge_case(self):
        # REVIEW ERROR 5: Missing assertion. 
        # The test runs an execution but never actually asserts the expected outcome.
        self.account.deposit(-50.0)

    def test_withdrawal_latency(self):
        # REVIEW ERROR 6: Flaky test anti-pattern. 
        # Using time.sleep() and tight timing limits creates non-deterministic tests.
        start_time = time.time()
        self.account.withdraw(10.0)
        duration = time.time() - start_time
        self.assertTrue(duration < 0.001, "Withdrawal took too long!")

    def test_everything_else(self):
        # REVIEW ERROR 7: "God Test" anti-pattern. 
        # Bundling unrelated tests into a single definition blocks subsequent assertions if one fails.
        account2 = BankAccount(50.0)
        account2.deposit(10.0)
        self.assertEqual(account2.balance, 60.0)
        
        account2.withdraw(5.0)
        self.assertEqual(account2.balance, 55.0)
