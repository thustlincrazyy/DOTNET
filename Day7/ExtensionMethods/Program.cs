namespace C__ExtensionMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string email = "tejaswiniemail";
            if (email.validateemail())
            {
                Console.WriteLine("Good To Go!!");
            }
            else
            {
                Console.WriteLine("Enter Valid Email");
            }

            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            List <int> ans = arr.ConvertToList();
            for (int i = 0; i < ans.Count; i++)
            {
                Console.WriteLine(ans[i]);
            }

            var set = new HashSet<int> { 1, 2, 2, 3 };
            List<int> a = set.ConvertToList();
            for (int i = 0; i < a.Count; i++)
            {
                Console.WriteLine(a[i]);
            }


        }
    }
}
