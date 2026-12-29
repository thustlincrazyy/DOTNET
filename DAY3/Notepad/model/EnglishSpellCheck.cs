using System;
using System.Collections.Generic;
using System.Text;
using Notepad.Interface;
namespace Notepad.model
{
    public class EnglishSpellChecker : ISpellCheck

    {   
        public void SpellCheck()
        {
            Console.WriteLine("English Spell Check Done!!");
        }
    }
}
