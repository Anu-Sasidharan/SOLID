namespace TestEmployee
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Employee emp = new Employee(1, "Anu", "Permanent", 400000);


            //decimal finalSalary = emp.CalculateSalary();

            //emp.SaveToDatabase();

            //emp.SendEmail();

            //Console.WriteLine(finalSalary);
            string[] words = { "sleepy","tired","angry"};
            List<string> topics=new List<string>() { "C#", "JS" };
            Print(topics);
            Print(words);
        }

        public static void  Print(IEnumerable<string> parameters)
        {
            foreach (var item in parameters)
            {
                Console.WriteLine(item);
            }
        }
    }
}
