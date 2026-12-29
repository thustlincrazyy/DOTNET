using System;
using System.Collections.Generic;
using System.Text;
using Notepad.Interface;

namespace Notepad.model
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
                default:
                    _somechecker = new EnglishSpellChecker();
                    break;

            }
            return _somechecker;
        }
    }
}
