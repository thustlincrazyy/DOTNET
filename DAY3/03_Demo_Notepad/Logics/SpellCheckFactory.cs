using System;
using System.Collections.Generic;
using System.Text;

namespace _03_Demo_Notepad.Logics
{
    public class SpellCheckerFactory
    {
        public ISpellCheck GetSomeSpellChecker(string lang)
        {
            ISpellCheck _somechecker = null;
            switch (lang)
            {
                case "en":
                    _somechecker = new EnglishSpellChecker();
                    break;
                case "sp":
                    _somechecker = new SpanishSpellCheck();
                    break;
                default:
                    _somechecker = new EnglishSpellChecker();
                    break;

            }
            return _somechecker;
        }
    }
}
