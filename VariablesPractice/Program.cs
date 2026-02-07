namespace VariablesPractice
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Whats your name?");
            String UserName = Console.ReadLine();
            Console.WriteLine($"HI {UserName}");
            
            
            Console.WriteLine("How old are you?");
            int UserAge;
            while (!int.TryParse(Console.ReadLine(), out UserAge))
            {
                Console.WriteLine("You did not enter a number");
            }
            if (UserAge >= 50)
            {
                Console.WriteLine($"WOW your {UserAge} is old");
            }
            else
            {
                Console.WriteLine("Nice thats a good Age");
            }
            
            
            Console.WriteLine("Are you married?  {Yes}  {No}");
           string IsMarried = Console.ReadLine();
            if (IsMarried.ToLower() == "yes")
            {
                Console.WriteLine("Congrats You are married");
            }
            else
            {
                Console.WriteLine("Awe Maybe some day");
            }


            bool HaveingFun = true;

            Console.WriteLine("Whats your favorite letter?");
            char letter;
            while (!char.TryParse(Console.ReadLine(), out letter))
            {
                Console.WriteLine("Try Again");
            }
            Console.WriteLine($"{letter} Is my favorite too!");

            Console.WriteLine($"so {UserName} we know your favorite letter is {letter} And that you are {UserAge} years old, and we know that {IsMarried}");
            










        }
    }
}