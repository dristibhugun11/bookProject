using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookConsoleApp
{
    public class BookFormatter
    {

        public string FormatTitle(string title)
        {
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            return textInfo.ToTitleCase(title.ToLower());
        }
    }



}

