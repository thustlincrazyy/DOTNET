namespace FilteredEmp
{
    internal class Program
    {
        static void Main(string[] args)
        {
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

            #region traditional way of filtering
            //Console.WriteLine("Enter city name: ");
            //string city = Console.ReadLine().ToLower();

            //List<Emp> filteredEmp = new List<Emp>();

            //foreach (var emp in allEmps)
            //{
            //    if (emp.Address.ToLower().StartsWith(city))
            //    {
            //        filteredEmp.Add(emp);
            //    }
            //}
            //foreach (var e in filteredEmp)
            //{
            //    e.EmpDetails();
            //}
            #endregion

            Console.WriteLine("Enter city name: ");
            string city = Console.ReadLine().ToLower();

            Predicate<Emp> predicate = (emp) => emp.Address.ToLower().StartsWith(city);
            List<Emp> filteredEmp = new List<Emp>();
            foreach(var emp in allEmps)
            {
                if (predicate(emp))
                {
                    filteredEmp.Add(emp);
                }
            }
            foreach (var emp in filteredEmp)
            {
                emp.EmpDetails();
            }
        }

    }
}
