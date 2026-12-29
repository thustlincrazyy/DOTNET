
using _03_Demo_Notepad.Logics;

namespace _03_Demo_Notepad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Notepad obj = new Notepad(null);
            obj.DoSpellCheck();

            SpellCheckerFactory spellCheckerFactory = new SpellCheckerFactory();
            ISpellCheck spellChecker = spellCheckerFactory.GetSomeSpellChecker("sp");
            Notepad obj1 = new Notepad(spellChecker);
            obj1.DoSpellCheck();
        }
    }
}
