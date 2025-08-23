using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Files_and_text
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string text = "Hello this is my first saved file! ";
            //File.WriteAllText("myFile.txt", text);
            //Console.WriteLine("File saved successfully!");
            string Createfile;



            string content = File.ReadAllText("myfile.txt");
            Console.WriteLine("File content: ");
            Console.WriteLine(content);

            Console.ReadLine();




        }
    }
}
