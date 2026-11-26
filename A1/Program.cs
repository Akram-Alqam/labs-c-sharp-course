namespace Syetsm;
public class Program{
    public static void Main(string[] args){
        string StudentName;
        Console.WriteLine("Enter Student name: ");
        StudentName = Console.ReadLine();
        int MidtermMark;
        Console.WriteLine("Enter your midterm mark: ");
        MidtermMark = int.Parse(Console.ReadLine());
        int AssignmentMark;
        Console.WriteLine("Enter your assignment mark: ");
        AssignmentMark = int.Parse(Console.ReadLine());
        int FinalExam;
        Console.WriteLine("Enter your final exam mark: ");
        FinalExam = int.Parse(Console.ReadLine());
        double calc=MidtermMark*(0.3)+AssignmentMark*(0.2)+FinalExam*(0.5);
        if(calc>=90&&calc<=100){
            Console.WriteLine("A");
        }
        else if(calc>=80&&calc<=90){
            Console.WriteLine("B");
        }
        else if(calc>=70&&calc<=79){
            Console.WriteLine("C");
        }
        else if(calc>=60&&calc<=69){
            Console.WriteLine("D");
        }
        else if(calc<=60){
            Console.WriteLine("F");
        }
        Console.ReadKey();
    }
}