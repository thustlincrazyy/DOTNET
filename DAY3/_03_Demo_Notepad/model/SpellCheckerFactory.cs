using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace 03_Demo_Notepad
{
    public class SpellCheckerFactory
{
    public ISpellCheck GetSomeSpellChecker(string lang)
    {
        ISpellCheck _somechecker = null;
        switch(lang)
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
