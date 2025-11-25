namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Printer printer = new Printer();

            // Call Print(string)
            printer.Print("Salena is smart girl.");

            // Call Print(int)
            printer.Print(25859);

            // Call Print(string, int)
            printer.Print("Repeat this message", 5);




            // NepaliTeacher object
            NepaliTeacher nepaliTeacher = new NepaliTeacher { Name = "Mr. Pushpa Sigdel" };
            nepaliTeacher.Teaching();
            nepaliTeacher.SalaryInfo();

            Console.WriteLine();

            // EnglishTeacher object
            EnglishTeacher englishTeacher = new EnglishTeacher { Name = "Ms. Sarita Gautam" };
            englishTeacher.Teaching();
            englishTeacher.SalaryInfo();
        }
    }
}
