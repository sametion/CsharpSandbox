using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ExtensionMethod;

    public static class StringExtensionMethod
    {
       public static string Capitalize(this string text)
        
    {
        return char.ToUpper(text[0]) + text.Substring(1);
    }

    
    }




