using Microsoft.AspNetCore.Identity;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Text;
using System.Security.Cryptography;
using System.Data;
using System.Reflection;
using System.Linq.Expressions;
using static School.Data.Constants.Constant;
using School.Data.Constants;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Globalization;

namespace School.Data.Helpers
{
    public class Utility
    {
        /// <summary>
        /// Returns current UTC datetime
        /// </summary>
        /// <returns></returns>
        public static DateTime GetCurrentDateTime()
        {
            return DateTime.UtcNow;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="date"></param>
        /// <param name="workDays"></param>
        /// <returns></returns>
        public static int GetMonthWorkingDays(DateTime date, List<int>? workDays)
        {
            int daysInMonth = DateTime.DaysInMonth(date.Year, date.Month);

            if (workDays != null)
            {
                daysInMonth = Enumerable.Range(1, daysInMonth)
                                        .Select(day => new DateTime(date.Year, date.Month, day))
                                        .Count(date => workDays.Contains((int)date.DayOfWeek));
            }

            return daysInMonth;
        }

        /// <summary>
        /// Return unix timestamp
        /// </summary>
        /// <returns></returns>
        public static string GetCurrentTimeStamp()
        {
            return Convert.ToString(new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds());
        }

        /// <summary>
        /// Get 8 char random password
        /// </summary>
        /// <param name="opts">PasswordOptions object</param>
        /// <returns></returns>
        public static string CreateRandomPassword(PasswordOptions opts)
        {
            if (opts == null) opts = new PasswordOptions()
            {
                RequiredLength = 8,
                RequiredUniqueChars = 4,
                RequireDigit = true,
                RequireLowercase = true,
                RequireNonAlphanumeric = true,
                RequireUppercase = true
            };

            string[] randomChars = new[] {
                "ABCDEFGHJKLMNOPQRSTUVWXYZ",    // uppercase 
                "abcdefghijkmnopqrstuvwxyz",    // lowercase
                "0123456789",                   // digits
                "!@$_-"                         // non-alphanumeric
            };

            Random rand = new Random(Environment.TickCount);
            List<char> chars = new List<char>();

            if (opts.RequireUppercase)
                chars.Insert(rand.Next(0, chars.Count),
                    randomChars[0][rand.Next(0, randomChars[0].Length)]);

            if (opts.RequireLowercase)
                chars.Insert(rand.Next(0, chars.Count),
                    randomChars[1][rand.Next(0, randomChars[1].Length)]);

            if (opts.RequireDigit)
                chars.Insert(rand.Next(0, chars.Count),
                    randomChars[2][rand.Next(0, randomChars[2].Length)]);

            if (opts.RequireNonAlphanumeric)
                chars.Insert(rand.Next(0, chars.Count),
                    randomChars[3][rand.Next(0, randomChars[3].Length)]);

            for (int i = chars.Count; i < opts.RequiredLength || chars.Distinct().Count() < opts.RequiredUniqueChars; i++)
            {
                string rcs = randomChars[rand.Next(0, randomChars.Length)];
                chars.Insert(rand.Next(0, chars.Count),
                    rcs[rand.Next(0, rcs.Length)]);
            }

            return new string(chars.ToArray());
        }

        /// <summary>
        /// Get SHA 256 hash of the string
        /// </summary>
        /// <param name="text">str</param>
        /// <returns></returns>
        public static String GetHash(string text)
        {
            // SHA512 is disposable by inheritance.  
            using (var sha256 = SHA256.Create())
            {
                // Send a sample text to hash.  
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(text));
                // Get the hashed string.  
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }

        /// <summary>
        /// Validate email address
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public static bool IsValidEmail(string email)
        {
            if (String.IsNullOrEmpty(email))
                return false;

            try
            {
                MailAddress m = new MailAddress(email);

                try
                {
                    return Regex.IsMatch(email,
                          @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                          @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$",
                          RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
                }
                catch (RegexMatchTimeoutException)
                {
                    return false;
                }
            }
            catch (FormatException)
            {
                return false;
            }
        }

        /// <summary>
        /// Function that creates an object from the given data row
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="row"></param>
        /// <returns></returns>
        public static T CreateItemFromRow<T>(DataRow row) where T : new()
        {
            // create a new object
            T item = new T();

            // set the item
            SetItemFromRow(item, row);

            // return 
            return item;
        }

        /// <summary>
        /// Function that set item from the given row
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        /// <param name="row"></param>
        public static void SetItemFromRow<T>(T item, DataRow row) where T : new()
        {
            // go through each column
            foreach (DataColumn c in row.Table.Columns)
            {
                // find the property for the column
                PropertyInfo p = item.GetType().GetProperty(c.ColumnName);

                // if exists, set the value
                if (p != null && row[c] != DBNull.Value)
                {
                    p.SetValue(item, row[c], null);
                }
            }
        }

        /// <summary>
        /// function that creates a list of an object from the given data table
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tbl"></param>
        /// <returns></returns>
        public static List<T> CreateListFromTable<T>(DataTable tbl) where T : new()
        {
            // define return list
            List<T> lst = new List<T>();

            // go through each row
            foreach (DataRow r in tbl.Rows)
            {
                // add to the list
                lst.Add(CreateItemFromRow<T>(r));
            }

            // return the list
            return lst;
        }

        /// <summary>
        /// Get date expression filter predicate
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filter"></param>
        /// <param name="customDate"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static Expression<Func<T, bool>> GetDateFilterExpression<T>(Filters.DateFilter filter)
        {
            ParameterExpression parameter = Expression.Parameter(typeof(T), "x");
            MemberExpression property = Expression.Property(parameter, Field.CreatedOn);

            switch (filter.DateFilterEnum)
            {
                case Enums.DateFilter.Today:
                    filter.StartDate = DateTime.Today;
                    filter.EndDate = DateTime.Today.AddDays(1).AddTicks(-1);
                    break;

                case Enums.DateFilter.Yesterday:
                    filter.StartDate = DateTime.Today.AddDays(-1);
                    filter.EndDate = DateTime.Today.AddTicks(-1);
                    break;

                case Enums.DateFilter.ThisWeek:
                    filter.StartDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    filter.EndDate = filter.StartDate.AddDays(7).AddTicks(-1);
                    break;

                case Enums.DateFilter.ThisMonth:
                    filter.StartDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    filter.EndDate = filter.StartDate.AddMonths(1).AddTicks(-1);
                    break;

                case Enums.DateFilter.ThisYear:
                    filter.StartDate = new DateTime(DateTime.Today.Year, 1, 1);
                    filter.EndDate = filter.StartDate.AddYears(1).AddTicks(-1);
                    break;

                case Enums.DateFilter.Custom:
                    filter.StartDate = filter.StartDate.Date;
                    filter.EndDate = filter.EndDate.Date.AddDays(1).AddTicks(-1);
                    break;
            }

            var startDateCondition = Expression.GreaterThanOrEqual(property, Expression.Constant(filter.StartDate));
            var endDateCondition = Expression.LessThanOrEqual(property, Expression.Constant(filter.EndDate));
            var finalCondition = Expression.AndAlso(startDateCondition, endDateCondition);

            return Expression.Lambda<Func<T, bool>>(finalCondition, parameter);
        }
        public static bool ValidateFileSize(long currentFileSize, int maxAllowedSize)
        {
            if (currentFileSize >= maxAllowedSize)
            {
                throw new ValidationException(string.Format(Message.FileUploadSize, maxAllowedSize / 1000));
            }
            return true;
        }

        /// <summary>
        /// Get Full name 
        /// </summary>
        /// <param name="firstName"></param>
        /// <param name="middleName"></param>
        /// <param name="lastName"></param>
        /// <returns></returns>
        public static string FormateFullName(string firstName, string middleName, string lastName)
        {
            return string.Join(" ", new[] { firstName, middleName, lastName }.Where(n => !string.IsNullOrWhiteSpace(n)));
        }

        /// <summary>
        /// Generate randon number
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        /// <summary>
        /// Generates a unique alphanumeric identifier with a specified length.
        /// </summary>
        /// <param name="length">Length of the identifier</param>
        /// <returns>Random unique identifier</returns>
        public static string GenerateUniqueIdentifier(int length)
        {
            const string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            StringBuilder identifier = new StringBuilder(length);
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] randomBytes = new byte[length];

                rng.GetBytes(randomBytes);

                for (int i = 0; i < length; i++)
                {
                    identifier.Append(characters[randomBytes[i] % characters.Length]);
                }
            }

            return identifier.ToString();
        }

        /// <summary>
        /// Get full  months date 
        /// </summary>
        /// <param month="1">current month</param>
        /// <param currentYear="2025">current year</param>
        /// <returns>FullMonthDate</returns>
        public static IEnumerable<DateTime> GetFullMonthDate(int month, int currentYear)
        {
            var daysInMonth = DateTime.DaysInMonth(currentYear, month);
            var fullMonthDates = Enumerable.Range(1, DateTime.Now.Month == month ? DateTime.Now.Day : daysInMonth)
                .Select(day => new DateTime(currentYear, month, day));
            return fullMonthDates;
        }

        /// <summary>
        /// Get time from string
        /// </summary>
        /// <param time="9:00 AM">current month</param>
        /// <param result="9:00 AM">current year</param>
        /// <returns>bool</returns>
        public static bool TryConvertIntoTime(string? time, out DateTime result)
        {
            return DateTime.TryParseExact(time, "h:mm tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
        }

    }
}
