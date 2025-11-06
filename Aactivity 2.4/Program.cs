using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aactivity_2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> jobs = new Queue<string>();
            int finished = 0;
            int choice;
            Console.WriteLine("Welcome to my JOB SCHEDULING");

            do
            {
                Console.WriteLine();
                Console.WriteLine("Choose what you want to do?");
                Console.WriteLine("1 - NEW JOB");
                Console.WriteLine("2 - FINISH JOB");
                Console.WriteLine("3 - SEARCH JOB");
                Console.WriteLine("4 - CURRENT JOB");
                Console.WriteLine("5 - DISPLAY ALL JOBS");
                Console.WriteLine("6 - COUNT JOBS");
                Console.WriteLine("7 - EXIT");
                Console.Write("Enter code: ");
                choice = int.Parse(Console.ReadLine());

                Console.WriteLine();

                if (choice == 1)
                {
                    Console.Write("Enter new job: ");
                    string job = Console.ReadLine();
                    jobs.Enqueue(job);
                    Console.WriteLine("New job has been added!");
                }
                else if (choice == 2)
                {
                    if (jobs.Count > 0)
                    {
                        jobs.Dequeue();
                        finished++;
                        Console.WriteLine("The current job has been marked FINISH.");
                        Console.WriteLine("Total number of finished job: " + finished);
                    }
                    else
                    {
                        Console.WriteLine("No job to finish.");
                    }
                }
                else if (choice == 3)
                {
                    Console.Write("Enter job to search: ");
                    string search = Console.ReadLine();
                    if (jobs.Contains(search))
                        Console.WriteLine("Job found!");
                    else
                        Console.WriteLine("Job not found.");
                }
                else if (choice == 4)
                {
                    if (jobs.Count > 0)
                        Console.WriteLine("Current job: " + jobs.Peek());
                    else
                        Console.WriteLine("No current job.");
                }
                else if (choice == 5)
                {
                    if (jobs.Count > 0)
                    {
                        Console.WriteLine("List of jobs:");
                        foreach (string j in jobs)
                            Console.WriteLine("- " + j);
                    }
                    else
                    {
                        Console.WriteLine("No JOB on the list.");
                    }
                }
                else if (choice == 6)
                {
                    Console.WriteLine("Total number of jobs: " + jobs.Count);
                }
                else if (choice == 7)
                {
                    Console.WriteLine("Exiting program...");
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }

            } while (choice != 7);
        }
    }
}