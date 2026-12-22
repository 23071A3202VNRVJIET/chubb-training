using ConsoleApp1;

class Program
{
    public static void Main(string[] args)
    {
        StudentNames ex1 = new StudentNames();
        ex1.Run();

        ProductPrices ex2 = new ProductPrices();
        ex2.Run();

        DepartmentManagement ex3 = new DepartmentManagement();
        ex3.Run();
    }
}