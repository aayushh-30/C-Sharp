using System.Diagnostics;

try
{
    int a = 10;
    int b = 0;

    int res = a / b;
    System.Console.WriteLine("Result : {0}",res);
    
}catch(Exception e)
{
    Debug.WriteLine("MC, zero se kyun divide hoga.");
    Console.WriteLine(e.Message);
    throw new Exception("MC");
}
finally
{
    System.Console.WriteLine("Over");
}