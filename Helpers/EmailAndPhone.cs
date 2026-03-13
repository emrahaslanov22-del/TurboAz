using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TurboAzApp.Helpers
{
    internal static class EmailAndPhone
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string pattern = @"^[\w\.-]+@([\w-]+\.)+[\w-]{2,4}$";
            return Regex.IsMatch(email, pattern);
        }

        public static bool IsValidAzerbaijanPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            string pattern = @"^(?:\+994|0)(50|51|55|70|77|99)\d{7}$";
            return Regex.IsMatch(phone, pattern);
        }
    }
}
