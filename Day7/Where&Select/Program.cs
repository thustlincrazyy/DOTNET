using System.Runtime.InteropServices;

namespace Where_Select
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region int[] , Where(), ToList() combination
            //int[] arr = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //var data = arr.Where(x => x % 2 == 0).ToList();
            //foreach (var item in data)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            List<Emp> allEmps = new List<Emp>() {
                new Emp(){Id = 11, Name = "Ramesh", Address="Pune" },
                new Emp(){Id = 12, Name = "Suresh", Address="Patana" },
                new Emp(){Id = 13, Name = "Jignesh", Address="Puri" },
                new Emp(){Id = 14, Name = "Prathamesh", Address="Mumbai" },
                new Emp(){Id = 15, Name = "Sarvesh", Address="Manali" },
                new Emp(){Id = 16, Name = "Ganesh", Address="Mandi" },
                new Emp(){Id = 17, Name = "Mahesh", Address="Kolhapur" },
                new Emp(){Id = 18, Name = "Dinesh", Address="Karad" },
                new Emp(){Id = 19, Name = "Dharmesh", Address="Solapur" },
                new Emp(){Id = 20, Name = "Nagesh", Address="Pune" },
                new Emp(){Id = 21, Name = "Bhavesh", Address="Panji" },
            };


            //string city = "p";
            //var result = from emp in allEmps
            //             where emp.Address.ToLower().StartsWith(city)
            //             select emp;

            //foreach (var emp in result)
            //{
            //    emp.EmpDetails();
            //}

            // if i want to return only name and add --> 1. Holder class 2.Anonymous Type


            string city = "p";
            var result = from emp in allEmps
                         where emp.Address.ToLower().StartsWith(city)
                         select new { HName = emp.Name, HAddress = emp.Address };


            foreach (var emp in result)
            {
                Console.WriteLine($"{emp.HName} {emp.HAddress}");
            }




            //string city = "p";
            //var result = from emp in allEmps
            //             where emp.Address.ToLower().StartsWith(city)
            //             select new Holder { HName = emp.Name, HAddress = emp.Address };

            //foreach (var emp in result)
            //{
            //    emp.EmpDetails();
            //}


            #region LINQ : 

            //var result = (from emp in allEmps
            //              where emp.Address.ToLower().StartsWith(city)
            //              select new Holder() { HName = emp.Name, HAddress = emp.Address });

            //var result2 = (from emp in allEmps
            //               where emp.Address.ToLower().StartsWith(city)
            //               select new { HName = emp.Name, HId = emp.Id });

            //var result3 = (from emp in allEmps
            //               where emp.Address.ToLower().StartsWith(city)
            //               select new { HId = emp.Id , HName = emp.Name , HAddress = emp.Address});

            //var result4 = (from emp in allEmps
            //               where emp.Address.ToLower().StartsWith(city)
            //               select (emp.Name,emp.Address));

            //foreach (var e in result4)
            //{
            //    //h.EmpDetails();

            //    Console.WriteLine($"Name : {e.Name}, Address: {e.Address}");
            //}
            #endregion
        }
    }
}
