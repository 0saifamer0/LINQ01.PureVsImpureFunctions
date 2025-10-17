using System;

namespace L03.ImperativeVsDeclarative
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IEnumerable<Person> people = new[]
            {
                new Person { Name =  "Ali Saleh", Age = 34, Telephone = "+1(123)456-7890"},
                new Person { Name =  "Rim Salem", Age = 19, Telephone = "+1(123)456-7891"},
                new Person { Name =  "Ola Salam", Age = 44, Telephone = "+1(123)456-7892"},
                new Person { Name =  "Huda Mohd", Age = 32, Telephone = "+1(123)456-7893"},
                new Person { Name =  "Omar Kadi", Age = 28, Telephone = "+1(123)456-7894"}
            };


            var result01 = FilterPeopleWithAgeLessThan(people, 30);
            Console.WriteLine("Age Less Than 30");
            Console.WriteLine("---------------");
            Print(result01);

            var result02 = FilterPeopleWithAgeGreaterThan(people, 32);
            Console.WriteLine("Age Greater Than 32");
            Console.WriteLine("---------------");
            Print(result02);

            var result03 = FilterPeopleWithAgeEqual(people, 19);
            Console.WriteLine("Age == 19");
            Console.WriteLine("---------------");
            Print(result03);



            var result04 = Filter(people, p => p.Age == 19);
            Console.WriteLine("Age == 19");
            Console.WriteLine("---------------");
            Print(result04);


            Console.ReadKey();
        }

        /*
            | Aspect                   | Imperative Programming                                      | Declarative Programming                                               
            | -----------              | ----------------------------------------------------------- | --------------------------------------------------------------------- 
            | Meaning                  | You tell the computer **how** to do something step by step. | You tell the computer **what** you want to achieve, not how to do it. 
            | Focus                    | Focuses on **control flow** (how things happen).            | Focuses on **result** (what the outcome should be).                   
            | Control over process     | High                                                        | Low                         
            | Abstraction level        | Low (detailed steps)                                        | High (describe outcome)     
            | Ease of debugging        | Easier to trace logic                                       | Harder (less visible logic) 
            | Code readability         | Sometimes verbose                                           | Usually concise             
            | Examples                 | `for`, `while`, `if`, manual logic                          | LINQ, SQL, HTML, CSS        
        */

        #region Imperative Code
        static IEnumerable<Person> FilterPeopleWithAgeLessThan(IEnumerable<Person> people, int age)
        {
            foreach (var person in people)
            {
                if (person.Age < age)
                    yield return person;
            }
        }

        static IEnumerable<Person> FilterPeopleWithAgeGreaterThan(IEnumerable<Person> people, int age)
        {
            foreach (var person in people)
            {
                if (person.Age > age)
                    yield return person;
            }
        }

        static IEnumerable<Person> FilterPeopleWithAgeEqual(IEnumerable<Person> people, int age)
        {
            foreach (var person in people)
            {
                if (person.Age == age)
                    yield return person;
            }
        }
        #endregion

        #region Declarative Code
        static IEnumerable<Person> Filter(IEnumerable<Person> people, Func<Person, bool> predicate)
        {
            foreach (var person in people)
            {
                if (predicate(person))
                {
                    yield return person;
                }
            }
        }
        #endregion

        static void Print(IEnumerable<Person> people)
        {
            foreach (var person in people)
            {
                Console.Write(" {");
                Console.Write($" Name: \"{person.Name}\"");
                Console.Write($", Age: {person.Age}");
                Console.Write($", Telephone: \"{person.Telephone}\"");
                Console.Write(" }");
                Console.WriteLine();
            }
        }
    }
}
