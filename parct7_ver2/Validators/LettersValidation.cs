using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace parct7_ver2.Validators
{
    public class LettersValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Поле обязательно для заполнения");
            }

            if (!input.All(c => char.IsLetter(c) || c == ' ' || c == '-'))
            {
                return new ValidationResult(false, "Разрешены только буквы, пробелы и дефисы");
            }

            return ValidationResult.ValidResult;
        }
    }
}
