using System;
public  class program
    { 
        static void Main(string[] args)
        {
        int[] num1={2,4,7,10,3,5};
        int[] num2={13,2,4,6};

        int[] num3=new int[num1.Length + num2.Length];

        Array.Sort(num1);
        foreach(int i in num1)
        {
            if(Array.IndexOf(num2,i) == -1)
            Console.WriteLine(i);
        }

        Array.Sort(num2);
        foreach (int j in num2)
        {
            if(Array.IndexOf(num2,j) == -1)
            Console.WriteLine(j);
        }

     
        }
    }
