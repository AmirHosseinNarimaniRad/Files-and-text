using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Files;
using Newtonsoft.Json;

namespace Files_and_text
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////////Write to a file///////////
            ///
            //string text = "Hello this is my first saved file! ";
            //File.WriteAllText("myFile.txt", text);
            //Console.WriteLine("File saved successfully!");
            //string Createfile;

            ////////Read from a file//////////
            ///
            //string content = File.ReadAllText("myfile.txt");
            //Console.WriteLine("File content: ");
            //Console.WriteLine(content);

            //Console.ReadLine();


            /////////Write to Json/////////
            ///
            //Person person = new Person { Age = 25, Name = "Amir" };

            //string json = JsonConvert.SerializeObject(person,Formatting.Indented);

            //File.WriteAllText("Person.json",json);

            //Console.WriteLine("Data saved");



            /////////Read from a json////////
            ///
            string readJson = File.ReadAllText("Person.json");

            Person loadedPerson = JsonConvert.DeserializeObject<Person>(readJson);


            Console.WriteLine($"Loaded: {loadedPerson.Name}, {loadedPerson.Age}");

            Console.ReadLine();


        }
    }
}
