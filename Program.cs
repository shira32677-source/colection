using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;


namespace colection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, List<Student>> classes = new Dictionary<string, List<Student>>();
            //אני קולטת נתונים ומכניסה אותם למילון שיצרתי לפני כן
            Console.WriteLine("כמה תלמידות להכניס?");
            int count = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Student s = new Student();

                Console.WriteLine("ת.ז:");
                s.Id = Console.ReadLine();
                Console.WriteLine("שם:");
                s.Name = Console.ReadLine();
                Console.WriteLine("גיל:");
                s.Age = int.Parse(Console.ReadLine());
                Console.WriteLine("כיתה:");
                s.ClassName = Console.ReadLine();

                //אם הכיתה עדיין לא קיימת אני יוצרת לי כיתה חדשה
                if (!classes.ContainsKey(s.ClassName))
                {
                    classes[s.ClassName] = new List<Student>();
                }

                classes[s.ClassName].Add(s);
            }

            //אני עוברת בפור על כל המילון בשביל לבדוק מי הילדה הכי צעירה בכיתה?  
            foreach (var item in classes)
            {
                Student young = item.Value.OrderBy(s => s.Age).First();
                Console.WriteLine($"כיתה {item.Key}: {young.Name}");
            }
            string stacking(string s)
            {
                int counter = 0;
                Stack < char >st= new Stack<char>();
                for(int i = 0; i < s.Length; i++) 
                { 
                   st.Push(s[i]);
                    counter++;
                }
                string result = "";
                for (int j = 0; j < counter; j++)
                    result+= st.Pop();
                Console.WriteLine(result);
                return result;
            }
             stacking("shira");

            bool shoger(string c1)
            {
                Dictionary<char, char> c2 = new Dictionary<char, char>();

                c2.Add(')', '(');
                c2.Add(']', '[');
                c2.Add('}', '{');
                Stack<char>char1= new Stack<char>();

                

                for (int i = 0; i < c1.Length; i++) 
                {
                    char ch = c1[i];
                    //אם יש לי תו סוגר
                    if (c2.ContainsKey(ch)) 
                    {
                        if(char1.Count == 0)//אם המחסנית ריקה
                            return false;
                        if (char1.Peek() != c2[ch])
                            return false;
                        char1.Pop();
                     }
                    else 
                    {                           
                       char1.Push(ch);
                    }
                     
                }

                  return char1.Count == 0; ;

            }
            Console.WriteLine(shoger("{[()]}"));   // True
            Console.WriteLine(shoger("(]"));       // False
            Console.WriteLine(shoger("(("));       // False
        }
    }
}
