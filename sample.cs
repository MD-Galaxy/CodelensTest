using System;
using System.IO;
using System.Collections.Generic;

namespace CodeReviewTest
{
    public class UserManager
    {
        // 1. SECURITY RISK: Hardcoded sensitive information
        private string connectionString = "Server=myServerAddress;Database=myDataBase;Uid=myUsername;Pwd=secretPassword123;";
        
        // 2. STYLE: Public field instead of a property; improper naming convention
        public List<string> User_List = new List<string>();

        // 3. CODE SMELL: Empty constructor serves no purpose
        public UserManager()
        {
        }

        public void ProcessUserData(string filePath, int userId)
        {
            // 4. BUG: Potential NullReferenceException (Path could be null)
            // 5. ANTI-PATTERN: Using a heavy try-catch block for control flow
            try
            {
                // 6. RESOURCE LEAK: StreamReader is not disposed (missing 'using' statement)
                StreamReader reader = new StreamReader(filePath);
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    User_List.Add(line);
                }
                
                // 7. LOGICAL BUG: The file is never closed if an exception happens earlier,
                // but even without exceptions, explicit Close() is worse than a using block.
                reader.Close(); 
            }
            catch (Exception ex)
            {
                // 8. ANTI-PATTERN: Catching general Exception and swallowing it (silent failure)
                // 9. ANTI-PATTERN: Console.WriteLine used for production logging
                Console.WriteLine("An error occurred"); 
            }

            // 10. LOGICAL BUG: Comparison operator mistake (always evaluates to true)
            if (userId == 0 || userId != 0)
            {
                // 11. PERFORMANCE: Inefficient string concatenation in a loop
                string report = "";
                for (int i = 0; i < 100; i++)
                {
                    report += "User entry: " + i.ToString() + "\n";
                }
            }
        }

        // 12. WARNING: Method declared but never used anywhere
        private void UnusedMethod()
        {
            // 13. BUG: Division by zero will crash if this ever runs
            int total = 100;
            int count = 0;
            int average = total / count; 
        }

        public string GetGreeting(string name)
        {
            // 14. BUG: Method returns null instead of throwing ArgumentNullException when input is invalid
            if (string.IsNullOrEmpty(name))
            {
                return null; 
            }

            // 15. PERFORMANCE: Boxed string formatting instead of string interpolation
            return string.Format("Hello, {0}. Today is {1}.", name, DateTime.Now);
        }
    }
}
