
using System.Security.Cryptography.X509Certificates;
using ConsoleApp1;

public class SingleNumber
{
    static async Task Main(string[] args)
    {
        PayoutSubmit.Submit();
        Console.ReadLine();
        

    }

    static int   DoSomething(int[] nums)
    {
     
        if(nums.Length==0 && nums == null)
        {
            return 0;
        }
        var count = nums.GroupBy(a => a).Select(x => x.Count()).ToList();
        int max = count.Max();
        return  count.Where(a => a == max).Sum();
       
    }
    //public static void Main(string[] args)
    //{
    //    // Test.Voice();
    //    int []ar = {1,2,4,5};
    //    Console.WriteLine(MissSinglrNumber(ar));

    //   // Console.WriteLine("Enter the Name:");
    //   // string Name = Console.ReadLine();
    //   // Console.WriteLine(  "Your Name is:"+Name);
    //   // Console.WriteLine("Enter the Age:");
    //   //     int Age=Convert.ToInt32(Console.ReadLine()); 
    //   //     int Age=Convert.ToInt32(Console.ReadLine()); 
    //   //     int Age=Convert.ToInt32(Console.ReadLine()); 
    //   // Console.WriteLine("your Age is:{0}" ,Age);
    //   //Console.ReadLine();
    //    /// Dynamicst(5);
    //}
    public static int MissSinglrNumber(int[] a2)
    {
        
        int sum=a2.Sum(a => a);
        int N = a2.Length+1;
        Console.WriteLine("Value of n:"+ N);
        int expectsum =( N * (N + 1) )/ 2;
       
        return (expectsum-sum);
    }
    public static void Dynamicst(int num)
    {
        for (int i = 0; i <= num; i++) {
            {
                for (int j = 0; j<=i;j++)
                {
                    
                    if(i == j)
                    {

                    }
                    else
                    {
                        Console.Write("*" + i);
                    }
                 

                }

                Console.WriteLine(" ");
            }
        }
    }
    
}