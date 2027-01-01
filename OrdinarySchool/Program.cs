using Microsoft.Data.SqlClient;
using OrdinarySchool.Data;
using OrdinarySchool.Models;
using System.Collections;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OrdinaryScool
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool menuBool = true;
            while (menuBool)
            {
                //Will help with queries later.
                //Necessary for helping the code blocks in case 1 and 2 to access student data.
                var dataContext = new OrdinarySchoolDbContext();

                Console.WriteLine("Welcome to the School database!");
                //Communication for the main menu to the user so that it is known what buttons to press.
                Console.WriteLine("Press [1] to access student data.");
                Console.WriteLine("Press [2] to access staff data.");
                Console.WriteLine("Press [3] to leave the database.");
                //Here the users choice is put into a variable to be used later.
                string inputString1 = Console.ReadLine();
                int inputNumber1;
                //Conversion and testing of the input value that has been received by the user.
                bool converted1 = int.TryParse(inputString1, out inputNumber1);
                if (converted1 == true)
                {
                    switch (inputNumber1)
                    {
                        case 1:
                            //Användaren får välja om de vill se studenterna sorterade på för- eller efternamn och om det ska vara stigande eller fallande sortering.
                            Console.WriteLine("Would you like to see data for students or staff?");
                            Console.WriteLine("Press [1] to access all student data.");
                            Console.WriteLine("Press [2] to access data for a specific class");

                            Console.WriteLine("Press [3] to add students to database.");
                            Console.WriteLine("Press [4] to return to main menu.");

                            
                            var unorderedStudents = dataContext.Students.Include(s => s.Class).ToList();
                            var orderedStudents = from unStudent in unorderedStudents orderby unStudent.FirstName select unStudent;

                            string inputString2 = Console.ReadLine();
                            int inputNumber2;

                            bool converted2 = int.TryParse(inputString2, out inputNumber2);
                            if (converted2 == true)
                            {
                                switch (inputNumber2)
                                {//Designed to print out all of the data of students into the console on command, and order them aphabetically.
                                    case 1:
                                        foreach (var student in orderedStudents)
                                        {
                                            Console.WriteLine(student.FirstName);
                                            Console.WriteLine(student.LastName);
                                            Console.WriteLine(student.PersonalId);
                                            //Separates the entries from eachother when they're printed.
                                            Console.WriteLine("----------------");
                                        }
                                        break;
                                    case 2:
                                        //This one has to more complicated than the one above. Likely requiring some additional user input to specify choice.

                                        //Communication telling the user to choose a class.
                                        Console.WriteLine("Choose a class among the following");
                                        Console.WriteLine("----------------");
                                        var classes = dataContext.Classes.ToList();
                                        //Prints out classes for the user to see before making a choice 
                                        foreach (var schoolClass in classes)
                                        {
                                            Console.WriteLine(schoolClass.ClassName);
                                        }
                                        Console.WriteLine("----------------");
                                        //Variable that stores the choice of the user.
                                        string chosenClass = Console.ReadLine();
                                        //Scales input up so that user is provided with access regardless of whether letters are small or not.
                                        string upperChosenClass = chosenClass.ToUpper();
                                        //Structure that verifies if the input is truly one of the classes.
                                        foreach (var student in unorderedStudents)
                                        {
                                            string classNameUpper = student.Class.ClassName.ToUpper();
                                            if (classNameUpper == upperChosenClass)
                                            {
                                                Console.WriteLine(student.FirstName);
                                                Console.WriteLine(student.LastName);
                                                Console.WriteLine(student.PersonalId);
                                            }
                                        }
                                        break;
                                    case 3:

                                        break;
                                    case 4:
                                        break;
                                }
                            }
                            break;
                        case 2:
                            //Användaren får välja om denna vill se alla anställda, eller bara inom en av kategorierna så som ex lärare.

                            //I must design a communication structure of several Console.WriteLine-statements to establish a larger message to the user here.
                            Console.WriteLine("Do you wish to see all employees, or only those of a certain profession?");
                            Console.WriteLine("Press [1] to access the information of all employees.");
                            Console.WriteLine("Press [2] Choose a specific profession.");
                            //I must design selection-structure below in order offer more options concerning the staff-related data.

                            //Here we'll put a selection structure.
                            string inputString3 = Console.ReadLine();
                            int inputNumber3;

                            bool converted3 = int.TryParse(inputString3, out inputNumber3);
                            //This is the groundwork for case 1.
                            var unordererdStaff = dataContext.Employees.ToList();
                            //Here we'll put the switch statement
                            switch (inputNumber3)
                            {
                                case 1:
                                    foreach (var employee in unordererdStaff)
                                    {
                                        Console.WriteLine(employee.EmployeeName);
                                        Console.WriteLine(employee.Profession);
                                    }
                                    break;
                                case 2:

                                    //Communication board
                                    Console.WriteLine("Which category of employees do you wish to see?");
                                    Console.WriteLine("Press [1] for teachers.");
                                    Console.WriteLine("Press [2] for the principal.");

                                    Console.WriteLine("Press [3] for administrators.");
                                    Console.WriteLine("Press [4] for cooks.");
                                    Console.WriteLine("Press [5] for technicians.");
                                    Console.WriteLine("Press [6] to head back to main menu.");
                                    //Input structure
                                    string userChoice = Console.ReadLine();
                                    int inputNumber4;
                                    bool converted4 = int.TryParse(userChoice, out inputNumber4);
                                    //Selection structure
                                    switch (inputNumber4)
                                    {
                                        case 1:
                                            //teachers.
                                            foreach (var employee in unordererdStaff)
                                            {
                                                string professionUpper = employee.Profession.ToUpper();
                                                if (professionUpper == "TEACHER")
                                                {
                                                    Console.WriteLine(employee.EmployeeName);
                                                    Console.WriteLine(employee.Profession);
                                                }
                                            }
                                            break;
                                        case 2:
                                            //principal
                                            foreach (var employee in unordererdStaff)
                                            {
                                                string professionUpper = employee.Profession.ToUpper();
                                                if (professionUpper == "PRINCIPAL")
                                                {
                                                    Console.WriteLine(employee.EmployeeName);
                                                    Console.WriteLine(employee.Profession);
                                                }
                                            }
                                            break;
                                        case 3:
                                            //administrators
                                            foreach (var employee in unordererdStaff)
                                            {
                                                string professionUpper = employee.Profession.ToUpper();
                                                if (professionUpper == "ADMINISTRATOR")
                                                {
                                                    Console.WriteLine(employee.EmployeeName);
                                                    Console.WriteLine(employee.Profession);
                                                }
                                            }
                                            break;
                                        case 4:
                                            //cooks
                                            foreach (var employee in unordererdStaff)
                                            {
                                                string professionUpper = employee.Profession.ToUpper();
                                                if (professionUpper == "COOK")
                                                {
                                                    Console.WriteLine(employee.EmployeeName);
                                                    Console.WriteLine(employee.Profession);
                                                }
                                            }
                                            break;
                                        case 5:
                                            //technicians
                                            foreach (var employee in unordererdStaff)
                                            {
                                                string professionUpper = employee.Profession.ToUpper();
                                                if (professionUpper == "TECHNICIAN")
                                                {
                                                    Console.WriteLine(employee.EmployeeName);
                                                    Console.WriteLine(employee.Profession);
                                                }
                                            }
                                            break;
                                        case 6:
                                            break;
                                    }
                                    break;
                            }
                            
                            break;
                        case 3:
                            //This turns the menu off and with it the entire console program that we have here.
                            menuBool = false;
                            break;
                    }
                }
                else
                {
                    //Error message.
                    Console.WriteLine("Error! Input value for menu navigation not a number.");
                }
            }
        }
    }
}