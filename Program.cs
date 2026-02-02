namespace user
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a userid!");
            string usersignin = Console.ReadLine();
     
            Console.WriteLine("Enter a password!");
            string userpass = Console.ReadLine();
            

            Console.WriteLine("\n");
            Console.WriteLine("---------------------");

            Console.WriteLine("Sign in!");

            Console.WriteLine("\n");

                int counter = 0;
            input:
                Console.WriteLine("User ID:");
                string usersignin1 = Console.ReadLine();

                Console.WriteLine("Password:");
                string userpass1 = Console.ReadLine();

            if(usersignin == usersignin1 && userpass == userpass1)
            {
                Console.WriteLine("You have signed in!");
            }
            else
            {
                while (counter < 2)

                {
                    if (usersignin != usersignin1)
                    {
                        counter++;
                        Console.WriteLine($"Incorrect information! Try again!");
                        goto input;

                    }
                    if (userpass != userpass1)
                    {
                        counter++;
                        Console.WriteLine($"Incorrect information! Try again!");
                        goto input;

                    }


                }
                if (counter >= 2)
                {
                    Console.WriteLine($"Access denied!");

                }
            }
        
        }
    }
}

 
