namespace Syetsm;
public class Program{
    public static void Main(string[] args){
        int m1;
        Console.WriteLine("Enter mark 1: ");
        m1 = int.Parse(Console.ReadLine());
        int m2;
        Console.WriteLine("Enter mark 2: ");
        m2 = int.Parse(Console.ReadLine());
        int m3;
        Console.WriteLine("Enter mark 3: ");
        m3 = int.Parse(Console.ReadLine());
        int m4;
        Console.WriteLine("Enter mark 4: ");
        m4 = int.Parse(Console.ReadLine());
        int m5;
        Console.WriteLine("Enter mark 5: ");
        m5 = int.Parse(Console.ReadLine());
        int m6;
        Console.WriteLine("Enter mark 6: ");
        m6 = int.Parse(Console.ReadLine());

        double[] arr = new double[6];
        arr[0]=m1;
        arr[1]=m2;
        arr[2]=m3;
        arr[3]=m4;
        arr[4]=m5;
        arr[5]=m6;
        Console.WriteLine("\n");
        Console.WriteLine("Average = " + arr.Sum()/arr.Length);
        Console.WriteLine("Highest Mark = " + arr.Max());
        Passed(arr,arr.Length);
    }
    static void Passed(double[] arr,int len){
        int cnt=0;
        for(int i=0;i<len;i++){
            if(arr[i]>=50)cnt++;
        }
        Console.WriteLine("Number of Passed Students = " + cnt);
    }
}