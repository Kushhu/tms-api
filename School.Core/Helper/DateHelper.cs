// <copyright file="DateHelper.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>15-07-2024</date>
// <summary>This is for all common date functin</summary>

namespace School.Core.Helper
{
    public static class DateHelper
    {
        /// <summary>
        /// Check the date is future year date or not
        /// </summary>
        /// <param name="model"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool DateInFutureYear(DateTime dateTime)
        {
            DateTime now = DateTime.UtcNow;

            if (dateTime.Year > now.Year)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Get day start time with date
        /// </summary>
        /// <returns></returns>
        public static DateTime GetDayStartTime()
        {
            return new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);           
        }

        /// <summary>
        /// Get day end time with date
        /// </summary>
        /// <returns></returns>
        public static DateTime GetDayEndTime()
        {
            return new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
        }

        /// <summary>
        /// Get First day of current month
        /// </summary>
        /// <returns></returns>
        public static DateTime GetMonthFirstDay()
        {
            return new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);
        }

        /// <summary>
        /// Get Last day of current month
        /// </summary>
        /// <returns></returns>
        public static DateTime GetMonthLastDay()
        {
            return new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 23, 59, 59).AddMonths(1).AddDays(-1);
        }
    }
}
