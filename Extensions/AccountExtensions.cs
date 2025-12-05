using DemoBankApp.Models;

namespace DemoBankApp.Extensions
{
    public static class AccountExtensions
    {
        private static int TaxNumberLength = 10;
        private static int IdCardLentgh = 9;
        private static int PassportLength = 8;

        /// <summary>
        /// Повертає повне ім'я особи
        /// </summary>
        /// <param name="person">Модель відображення особи</param>
        /// <returns>Повне ім'я особи у порядку: Прізвище Ім'я По батькові (за наявності)</returns>
        public static string GetFullName(this AccountModel person)
        {
            return string.Join(' ', person.LastName, person.FirstName, person.MiddleName);
        }

        /// <summary>
        /// Визначає персональний ідентифікатор у порядку: РНОКПП, ID-картка або паспорт
        /// </summary>
        /// <param name="person">Персона</param>
        /// <returns>Персональний ідентифікатор або null</returns>
        public static string? GetPersonalIdentifier(this AccountModel person)
        {
            if (!string.IsNullOrEmpty(person.TaxNumber))
            {
                return person.TaxNumber; // 10 цифр
            }

            return !string.IsNullOrEmpty(person.PassportSeries)
                ? $"{person.PassportSeries!}{person.PassportNumber!}" // 8 символів, наприклад, КС123456
                : person.PassportNumber!; // Номер ID-картки (9 цифр)
        }

        public static bool IsTaxNumber(this string inputString)
        {
            if (string.IsNullOrEmpty(inputString))
            {
                return false;
            }

            return inputString.Length == TaxNumberLength;
        }

        public static bool IsIdCard(this string inputString)
        {
            if (string.IsNullOrEmpty(inputString))
            {
                return false;
            }

            return inputString.Length == IdCardLentgh;
        }

        public static bool IsPassport(this string inputString)
        {
            if (string.IsNullOrEmpty(inputString))
            {
                return false;
            }

            return inputString.Length == PassportLength;
        }
    }
}
