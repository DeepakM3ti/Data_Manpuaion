using System;
using System.Xml.Serialization;

namespace Data_Manpuaion
{
    public class Sudent
    {
        public static void Main(string[] args)
        {
            Program d = new Program();
            int choice;
            do
            {
                Console.WriteLine("------Sudent Mangement system-------");
                Console.WriteLine("1.Insert students ");
                Console.WriteLine("2.Display Students");
                Console.WriteLine("3. Update Sudents");
                Console.WriteLine("4.Delete Students");
                Console.WriteLine("5.GetbyId");
                Console.WriteLine("6.Exist");
                Console.WriteLine("===============================");
                Console.WriteLine("Enter Youor Choice");
                choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();
                switch(choice)
                {
                    case 1:
                        Console.WriteLine("Enter the StudId");
                        int StudId = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter the Name");
                        String Name = Console.ReadLine();

                        Console.WriteLine("Enter the Email");
                        string Email = Console.ReadLine();


                        Console.WriteLine("Enter the Age");
                        int Age = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter the DeptId");
                        int DeptID = Convert.ToInt32(Console.ReadLine());

                        d.InsertStudent(StudId, Name, Email, Age, DeptID);
                        break;

                    case 2:
                        d.DisplayStudent();

                        break;

                    case 3:

                        Console.WriteLine("Enter the StudId to update  ");
                        StudId = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter the new Name");
                        Name = Console.ReadLine();

                        Console.WriteLine("Enter the new Email");
                        Email = Console.ReadLine();


                        Console.WriteLine("Enter the new Age");
                        Age = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter the new DeptId");
                         DeptID = Convert.ToInt32(Console.ReadLine());

                        d.UpdateSudent(StudId, Name, Age, Email, DeptID);
                        break;
                    case 4:
                        Console.WriteLine("Enter the StudId to Delete");
                        StudId = Convert.ToInt32(Console.ReadLine());
                        d.DeleteStudent(StudId);
                        break;
                    case 5:
                        Console.WriteLine("Enter the StudId To search");
                        StudId= Convert.ToInt32(Console.ReadLine());
                        d.GetById(StudId);
                        break;

                    case 6:
                          Console.WriteLine("Exiting the program... Goodbye!");
                          break;


                     default:
                        Console.WriteLine("Invalid Choice Please Try Again");
                        break;

                }
                Console.WriteLine("\n press to Continue");
                Console.ReadLine();
                
            }
            while (choice!=6);
        }

    }
}
