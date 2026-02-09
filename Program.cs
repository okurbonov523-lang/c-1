using System;

public class MainClass
{
    public static void Main()
    {
        int max=int.MinValue;
        
        for(;;)
        {
        int a = Convert.ToInt32(Console.ReadLine());
            if(a==0) break;
            if(a>max) max=a;
        }
        Console.WriteLine(max);
    }
}

using System;

public class MainClass
{
    public static void Main()
    {
        int max=int.MinValue;
        
        for(;;)
        {
        int a = Convert.ToInt32(Console.ReadLine());
            if(a==0) break;
            if(a>max) max=a;
        }
        Console.WriteLine(max);
    }
}

using System;

public class MainClass
{
    public static void Main()
    {
        int cnt=0;
        for(;;)
        {
        int a=Convert.ToInt32(Console.ReadLine());
            if(a==0) break;
            else cnt++;
        }
        Console.WriteLine(cnt);
    }
}

using System;

public class MainClass
{
    public static void Main()
    {
        int s=0;
        int sum=0;
        for(;;)
        {
        int a=Convert.ToInt32(Console.ReadLine());
           
        sum+=a;
            s++;
             if(a==0) break;
        }
        Console.WriteLine($"{sum/s}")
    }
}

using System;

public class MainClass
{
    public static void Main()
    {
        int sum=0;
        int pew=0;
        for(;;)
        {
        int a=Convert.ToInt32(Console.ReadLine());
            if(a==0 && pew==0) break;
            sum+=a;
            pew=a;
        }
        Console.WriteLine(sum);
    }
}

using System;

public class MainClass
{
    public static void Main()
    {
        int count=0;
        int pew=Convert.ToInt32(Console.ReadLine());
        for(;;)
        {
        int a=Convert.ToInt32(Console.ReadLine());
            if(a==0) break;
            if(a>pew) count++;
            pew=a;
        }
        Console.WriteLine(count);
    }
}


// int a, b, cnt = 0;
// a = Convert.ToInt32(Console.ReadLine());
// for(;;)
// {
//     b = Convert.ToInt32(Console.ReadLine());
//     if(b == 0) break;
//     if(b > a) cnt++;
//     a = b;
// }
// System.Console.WriteLine(cnt);



// int a, b, c, cnt = 0;
// a = Convert.ToInt32(Console.ReadLine());
// b = Convert.ToInt32(Console.ReadLine());
// for(;;)
// {
//     c = Convert.ToInt32(Console.ReadLine());
//     if(c == 0) break;
//     if(b > a && b > c) cnt++;
//     a = b;
//     b = c;
// }
// System.Console.WriteLine(cnt);



// int x, mx = - 999, cnt = 0;
// for(;;)
// {
//     x = Convert.ToInt32(Console.ReadLine());
//     if(x == 0) break;
//     if(x > mx)
//     {
//         mx = x;
//         cnt = 1;
//     }
//     else if(x == mx)
//     {
//         cnt++;
//     }    
// }
// System.Console.WriteLine(cnt);


// int x, mx1 = int.MinValue, mx2 = int.MinValue;
// for(;;)
// {
//     x = Convert.ToInt32(Console.ReadLine());
//     if(x == 0) break;
//     if(x>mx1)
//     {
//         mx2=mx1;
//         mx1 = x;
//     }
//     else if(x > mx2 && x < mx1) mx2 = x;
    
// }
// System.Console.WriteLine(mx2);



// int x = Convert.ToInt32(Console.ReadLine()), cnt = 1, maxcnt = 1;

// for (;;)
// {
//     int y = Convert.ToInt32(Console.ReadLine());
//     if (y == 0) break;

//     if (y == x) cnt++;
//     else cnt = 1;

//     if (cnt > maxcnt) maxcnt = cnt;

//     x = y;
// }

// Console.WriteLine(maxcnt);