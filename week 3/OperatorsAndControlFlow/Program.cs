namespace OperatorsAndControlFlow
{
    class Program
    {
        static void Main()
        {
            // Task 1: College Reward Points
            int points = 10;
            points += 5;
            points *= 2;
            Console.WriteLine($"Final points: {points}");

            bool atLeast25 = points >= 25;
            Console.WriteLine($"At least 25 points: {atLeast25}");

            int afterPost = points++;
            Console.WriteLine($"points++ returned {afterPost}; points is now {points}");

            int afterPre = ++points;
            Console.WriteLine($"++points returned {afterPre}; points is now {points}");
        

            int marks =72;
            int attendance = 80;
            string grade;
            if (marks >= 80)
            {
                grade ="A";
            }
            else if
         
              (marks >= 65)
            {
                grade ="B";
            }
            else if (marks >= 50)
            {
                grade ="A";
            }
            else 
            {
                grade ="Fail";
            }
            bool isEligible = (marks >= 50 && attendance >= 75);
        
            Console.WriteLine($"Marks: {marks}, Attendance: {attendance}");
            Console.WriteLine($"Grade: {grade}");
            Console.WriteLine($"Pass eligible: {isEligible}");

            Console.WriteLine();
            
            int choice =2;
            Console.WriteLine("Library Menu");
            Console.WriteLine("1. Borrow   2. Return   3. Renew");
            Console.WriteLine($"Selected choice: {choice}");

            switch(choice)
            {
               case 1:
               Console.WriteLine("You selected borrow.");
               break;
               case 2:
               Console.WriteLine("You selected return.");
               break;
               case 3:
               Console.WriteLine("You selected Renew.");
               break;
               default:
               Console.WriteLine("Invalid choice.");
               break;
            }
            string? userName = null;
            string displayName = userName ?? "Guest";
            Console.WriteLine($"DisplayName: {displayName}");

            userName ??= "Guest";
            Console.WriteLine ($"DisplayName ??=: {displayName}");
            Console.WriteLine();

            Console.WriteLine("Daily attendance:");
            foreach (int present in dailyAttendance)
            {
                Console.WriteLine($"  {present}");
                total += present;
            }
            Console.WriteLine($"Total attendance: {total}");

            for (int i = 0; i < dailyAttendance.Length; i++)
            {
                Console.WriteLine($"Day {i + 1}: {dailyAttendance[i]}");
            }

            int countdown = 3;
            while (countdown >= 1)
            {
                Console.WriteLine(countdown);
                countdown--;
            }

            bool runAgain = false;
            do
            {
                Console.WriteLine("Attendance recorded");
            }
            while (runAgain);

        

        }

    }
}