namespace Zoo
{
    internal class Program
    {
         internal static void Main(string[] args)
        {
            ZooObserver observer = new ZooObserver();
            
            observer.Run();
        }
    }
}