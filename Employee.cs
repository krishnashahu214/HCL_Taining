//Employee .net training

// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;
using System.Collections.Generic;

public class HelloWorld {

    public class Employees {
        static Dictionary<int, string> employees = new Dictionary<int, string>();
        private static int id = 1;
        public void add_employee(string name) {   
            employees.Add(id++, name);
            Console.WriteLine("Addition successfull!");
        }
        public void remove_employee(int eid) {
            employees.Remove(eid);
            Console.WriteLine("Removal successfull!");
        }
        public void get_employee(int eid) {
            if (employees.TryGetValue(102, out string name)) {
                Console.WriteLine(name);
            }
            else {
                Console.WriteLine("Employee not found !");
            }
        }
        public void display () {
            foreach (KeyValuePair <int, string> employee in employees) {
                Console.WriteLine(employee.Key + " " + employee.Value);
            }
        }
    }
    
    public static void Main(string[] args) {
        Employees hcl = new Employees();
        int choice;
        do
        {
            Console.WriteLine("\n====== MAIN MENU ======");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. Remove Employee ");
            Console.WriteLine("3. Find Employee");
            Console.WriteLine("4. Display all Employees ");
            Console.WriteLine("8. Exit");

            Console.Write("Enter Choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    String name = Console.ReadLine();
                    hcl.add_employee(name);
                    break;

                case 2: 
                    int did = int.Parse(Console.ReadLine());
                    hcl.remove_employee(did);
                    break;

                case 3: 
                    int lid = int.Parse(Console.ReadLine());
                    hcl.get_employee(lid);
                    break;

                case 4:
                    hcl.display();
                    break;
                
            }

        } while (choice != 8);
    }
}