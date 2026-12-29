using System;
using System.Collections.Generic;
using System.Text;

namespace _03_Demo_Notepad.Logics
{
    public class Notepad
    {
        public void Cut()
        {
            Console.WriteLine("In cut method..");
        }

        public void Save()
        {
            Console.WriteLine("In save method");
        }
        public void edit()
        {
            Console.WriteLine("In save edit");
        }

        public void paste()
        {
            Console.WriteLine("In paste Method");
        }

        private ISpellCheck _checker = null;

        public Notepad(ISpellCheck checker)
        {
            if (checker == null)
            {
                this._checker = new EnglishSpellChecker();
            }
            else
            {
                this._checker = checker;
            }
        }
        
        

        public void DoSpellCheck()
        {
            _checker.SpellCheck();
        }
    }
}
