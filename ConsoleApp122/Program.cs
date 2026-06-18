using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp122
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList list = new ArrayList();
            list.Add("Rama");
            list.Add("Sita");
            list.Add("Krishna");
            list.Add("Radha");
            Console.WriteLine("list of elements are");
            foreach(var item in list)
            {
                Console.WriteLine("student name is "+item);
            }
            Hashtable ht = new Hashtable();
            ht.Add(1,"Rama");
            ht.Add(2,"Sita");
            ht.Add(3,"Krishna");
            ht.Add(4,"Radha");
            Console.WriteLine("hash table elements");
            foreach(DictionaryEntry entry in ht)
            {
             Console.WriteLine("key is:" + entry.Key + "," + "Value is:" + entry.Value);
            }
            Queue queue = new Queue();
            queue.Enqueue("Rama");
            queue.Enqueue("Sita");
            queue.Enqueue("Krishna");
            queue.Enqueue("Radha");
            Console.WriteLine("queue elements are");
            foreach(var item in queue)
            {
                Console.WriteLine("all studen tstand in a line "+item);
            }
          Console.WriteLine("remaining student:" + queue.Dequeue());
            Stack stack = new Stack();
            stack.Push("C#");
            stack.Push("SQL");
            stack.Push("Angular");
            Console.WriteLine("Popped books to student  are:"+stack.Pop());
            Console.WriteLine("reaming books :");
          
            foreach (var item in stack)
            {
                Console.WriteLine("distrube the books to studnt: " + item);
            }

        }
    }
}
