using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Smart_License_System
{
    public class clsValidation
    {
        public static bool ValidationEmail(string email)
        {
            var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            var regex = new Regex(emailPattern);
            return regex.IsMatch(email);
        }

        public static bool IsNumber(string input)
        {
            float number;

            return float.TryParse(input, out number);
        }
    }
}
