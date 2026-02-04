// See https://aka.ms/new-console-template for more information
using System;
using System.Numerics;
class Program
{
    static void Main()
    {
        /* int age = 21;
         string name = "Akash";
         bool isIntern = true;
         /* if (isIntern)
          {
              Console.WriteLine("Yeahh" + name);
          }
          else
          {
                         Console.WriteLine("Nooo" + name);
          }
          int[] arr = new int[5];
          for(int i = 0; i < arr.Length; i++)
          {
              Console.WriteLine("ENTER THE NUMBER BRO"+i);
              arr[i] = int.Parse(Console.ReadLine());
          }
             for(int i = 0; i < arr.Length; i++)
          {
              Console.WriteLine("This is the number" + arr[i]);
          }*/

        /*  Console.WriteLine("Welcome to Calculator");
      int choice;


      do {
          int num1, num2;
          Console.WriteLine("Enter first number:");
          num1 = int.Parse(Console.ReadLine());
          Console.WriteLine("Enter second number");
          num2 = int.Parse(Console.ReadLine());
          Console.WriteLine("1. Addition");
          Console.WriteLine("2. Subtraction");
          Console.WriteLine("3. Multiplication");
          Console.WriteLine("4. Division");
          Console.WriteLine("0: Exit");
           choice = int.Parse(Console.ReadLine());
          if (choice > 4)
          {
              Console.WriteLine("NOT A VALID INPUT");
          }
          else
          {
              switch (choice)
              {
                  case 1:
                      Console.WriteLine($"ans is {num1 + num2}");
                      break;


                  case 2:
                      Console.WriteLine("ans is" + (num1 - num2));
                      break;

                  case 3:
                      Console.WriteLine("ans is" + (num1 * num2));
                      break;

                  case 4:
                      {
                          if (num2 == 0)
                          {
                              Console.WriteLine("Cannot divide by zero");
                          }
                          else
                          {
                              Console.WriteLine("ans is" + (num1 / num2));
                          }
                          break;
                      }

                  default:
                      {
                          Console.WriteLine("INVALID INPUT");
                          break;
                      }

              }
          }
      } while (choice!=0);*/

        Console.WriteLine("Ascending Order example");
        int a, b, c;
        Console.WriteLine("Enter first number: ");
        a = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter second number: ");
        b = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter third number: ");
        c = int.Parse(Console.ReadLine());

        if (a > b)
        {
            if (a > c)
            {
              
                if (b > c)
                {
                    Console.WriteLine($"{a},{b},{c}");
                }
                else {
                    Console.WriteLine($"{a},{c},{b}");
                }

            }

        }
        else if (b > a) {
            if (b > c)
            {
                if (a > c) { 
                    Console.WriteLine($"{b},{a},{c}");
                }
                else
                {
                    Console.WriteLine($"{b},{c},{a}");
                }
            }
            
                }

        else if (c > a)
        {
            if(c > b)
            {
                Console.WriteLine($"{c},{b},{a}");
            }
            else
            {
                Console.WriteLine($"{b},{c},{a}");
            }
        }

    }
}

