namespace BCTF5_NC_Homework_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {

                Console.WriteLine("1. Print Number");
                Console.WriteLine("2. Number Sum");
                Console.WriteLine("3. Student List");
                Console.WriteLine("4. Check Password");
                Console.WriteLine("5. Guess The Number");
                Console.WriteLine("6. Calculator");
                Console.WriteLine("7. Array Elements");
                Console.WriteLine("8. Star Triangle");
                Console.WriteLine("9. Multiplication Table");
                Console.WriteLine("10. Student Management System");
                Console.Write("Choose number: ");

                try
                {
                    byte number = Convert.ToByte(Console.ReadLine());


                    Console.WriteLine();
                    switch (number)
                    {
                        case 1:
                            PrintNumbers();
                            break;
                        case 2:
                            NumberSum();
                            break;
                        case 3:
                            StudentList();
                            break;
                        case 4:
                            CheckPassword();
                            break;
                        case 5:
                            GuessTheNumber();
                            break;
                        case 6:
                            Calculator();
                            break;
                        case 7:
                            ArrayElements();
                            break;
                        case 8:
                            StarTriangle();
                            break;
                        case 9:
                            MultiplicationTable();
                            break;
                        case 10:
                            StudentManagementSystem();
                            break;
                        default:
                            Console.WriteLine("Invalid operation");
                            break;
                    }
                    Console.WriteLine("Press Enter to start again");
                    Console.ReadLine();
                    Console.Clear();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.StackTrace);
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        static void StudentManagementSystem()
        {
            Console.WriteLine("------------------- Student Management System -------------------");




            List<string> students = [];
            List<double> grades = [];

            int option;


            do
            {
                Console.WriteLine();
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Check student list");
                Console.WriteLine("3. Check student grades");
                Console.WriteLine("4. Average grade");
                Console.WriteLine("5. Quit");
                Console.Write("Enter your option:");
                option = Convert.ToInt32(Console.ReadLine());
                switch (option)
                {
                    case 1:
                        Console.WriteLine();
                        Console.Write("Enter student name:");

                        students.Add(Console.ReadLine());

                        Console.Write("Enter student grade:");
                        try
                        {
                            double grade = Convert.ToDouble(Console.ReadLine());
                            if (grade > 100 || grade < 0)
                            {
                                throw new ArgumentOutOfRangeException();
                            }
                            grades.Add(grade);

                        }
                        catch (ArgumentOutOfRangeException e)
                        {
                            Console.WriteLine(e.Message);
                            if (students.Count != 0)
                            {
                                students.RemoveAt(students.Count - 1);

                            }
                        }
                        catch (FormatException e)
                        {
                            Console.WriteLine(e.Message);
                            if (students.Count != 0)
                            {
                                students.RemoveAt(students.Count - 1);
                            }
                        }
                        break;
                    case 2:
                        Console.WriteLine();
                        Console.WriteLine("Student list: ");
                        foreach (var item in students)
                        {
                            Console.WriteLine(item);
                        }
                        break;
                    case 3:
                        Console.WriteLine();
                        Console.WriteLine("Student Grades: ");
                        for (int i = 0; i < students.Count; i++)
                        {
                            Console.WriteLine("Student name: " + students.ElementAt(i) + ", Grade: " + grades.ElementAt(i));
                        }
                        break;
                    case 4:
                        Console.WriteLine();
                        double sum = 0;
                        for (int i = 0; i < grades.Count; i++)
                        {
                            sum += grades.ElementAt(i);
                        }
                        Console.WriteLine("Average grade is: " + sum / grades.Count);
                        break;


                }
                Console.WriteLine();
            } while (option != 5);

        }

        static void MultiplicationTable()
        {
            Console.WriteLine("------------------- Multiplication Table -------------------");
            Console.Write("How many tables do you want?: ");
            int tableCount = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= tableCount; i++)
            {
                for (int k = 1; k <= 10; k++)
                {
                    Console.WriteLine(i + " * " + k + " = " + i * k);
                }
                Console.WriteLine();
            }
        }

        static void StarTriangle()
        {
            Console.WriteLine("------------------- Star Triangle -------------------");
            Console.Write("Enter the triangle size: ");
            int length = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < length; i++)
            {
                for (int k = 0; k <= i; k++)
                {
                    Console.Write('*');
                }
                Console.WriteLine();
            }
        }

        static void ArrayElements()
        {
            Console.WriteLine("------------------- Array Elements -------------------");
            int[] numbers = { 10, 25, 30, 45, 50, 65, 70 };
            Console.Write("{");
            foreach (var number in numbers)
            {
                Console.Write(number + ", ");
            }
            Console.WriteLine("}");

            int maxNumber = numbers[0];
            int minNumber = numbers[0];
            int sum = 0;
            int evenNumbersCounter = 0;
            foreach (int number in numbers)
            {
                sum += number;

                if (number > maxNumber)
                {
                    maxNumber = number;
                }

                if (minNumber > number)
                {
                    minNumber = number;
                }

                if (number % 2 == 0)
                {
                    evenNumbersCounter++;
                }
            }

            Console.WriteLine("Sum of the numbers is: " + sum);
            Console.WriteLine("The biggest number is: " + maxNumber);
            Console.WriteLine("The smallest number is: " + minNumber);
            Console.WriteLine("Even numbers is: " + evenNumbersCounter);


        }

        static void Calculator()
        {
            Console.WriteLine("------------------- Calculator -------------------");
            Console.Write("Enter first number: ");
            try
            {
                long firstNumber = Convert.ToInt64(Console.ReadLine());
                Console.Write("Enter second number: ");
                long secondNumber = Convert.ToInt64(Console.ReadLine());

                Console.Write("Enter operation(+, -, *, /): ");
                char operation = Convert.ToChar(Console.ReadLine());

                if (operation != '+' || operation != '-' || operation != '/' || operation != '*')
                {

                    throw new FormatException();
                }

                switch (operation)
                {
                    case '+':
                        Console.WriteLine(firstNumber + " + " + secondNumber + " = " + (firstNumber + secondNumber));
                        break;
                    case '-':
                        Console.WriteLine(firstNumber + " - " + secondNumber + " = " + (firstNumber - secondNumber));
                        break;
                    case '*':
                        Console.WriteLine(firstNumber + " * " + secondNumber + " = " + (firstNumber * secondNumber));
                        break;
                    case '/':
                        try
                        {
                            Console.WriteLine(firstNumber + " / " + secondNumber + " = " + (firstNumber / secondNumber));

                        }
                        catch (DivideByZeroException e)
                        {
                            Console.WriteLine(e.Message);
                        }
                        break;

                }
            }
            catch (FormatException e)
            {
                Console.WriteLine(e.Message);

            }

        }

        static void GuessTheNumber()
        {
            Console.WriteLine("--------------------------- Guess The Number ---------------------------");
            int secretNumber = Random.Shared.Next(100);
            int guess;

            do
            {
                Console.Write("Guess the number: ");
                guess = Convert.ToInt32(Console.ReadLine());

                if (guess > secretNumber)
                {
                    Console.WriteLine("Too high!");
                }
                else if (guess < secretNumber)
                {
                    Console.WriteLine("Too low!");
                }
                else
                {
                    Console.WriteLine("Correct!");
                }
            } while (guess != secretNumber);
        }

        static void CheckPassword()
        {
            Console.WriteLine("--------------------------- Check Password ---------------------------");
            string password = "admin123";
            string userPassword;
            while (true)
            {
                Console.Write("Enter password: ");

                userPassword = Console.ReadLine();

                if (userPassword.Equals(password))
                {
                    Console.WriteLine("Welcome to the system!");
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong password try again!");
                }
            }


        }

        static void PrintNumbers()
        {
            Console.WriteLine("--------------------------- Print Numbers ---------------------------");
            Console.WriteLine("1. Even numbers");
            Console.WriteLine("2. Odd numbers");
            Console.WriteLine("3. All numbers");
            Console.Write("Choose Number: ");
            try
            {
                byte number = Convert.ToByte(Console.ReadLine());
                switch (number)
                {
                    case 1:
                        for (byte i = 1; i <= 100; i++)
                        {
                            if (i % 2 == 0)
                            {
                                Console.WriteLine(i);
                            }
                        }
                        break;
                    case 2:
                        for (byte i = 1; i <= 100; i++)
                        {
                            if (i % 2 != 0)
                            {
                                Console.WriteLine(i);
                            }
                        }
                        break;
                    case 3:
                        for (byte i = 1; i <= 100; i++)
                        {
                            Console.WriteLine(i);
                        }
                        break;
                }

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }

        }

        static void NumberSum()
        {
            Console.WriteLine("---------------------------  Numbers Sum ---------------------------");
            Console.Write("Enter the number: ");
            try
            {

                ulong number = Convert.ToUInt64(Console.ReadLine());
                ulong sum = 0;
                for (ulong i = 1; i < number; i++)
                {
                    sum += i;
                }
                Console.WriteLine("Sum is: " + sum);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
                Console.ReadLine();
                Console.Clear();
            }

        }

        static void StudentList()
        {
            Console.WriteLine("--------------------------- Student List ---------------------------");

            string[] students =
            {
                "Nika",
                "Giorgi",
                "Ana",
                "Mariam",
                "Luka"
            };
            Console.WriteLine("Students: ");
            foreach (string student in students)
            {
                Console.WriteLine(student);
            }
            Console.WriteLine("Student count: " + students.Length);
            Console.WriteLine();

            foreach (string student in students)
            {
                Console.WriteLine("#" + Random.Shared.Next(100, 999) + " " + student);
            }
            Console.WriteLine();

            Console.WriteLine("Students with long name:");
            foreach (string student in students)
            {
                if (student.Length > 4)
                {

                    Console.WriteLine(student);
                }
            }

        }
    }
}


