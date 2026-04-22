using System;

namespace DateApp.Models
{
    public enum WeekDay
    {
        Monday,    // 0
        Tuesday,   // 1
        Wednesday, // 2
        Thursday,  // 3
        Friday,    // 4
        Saturday,  // 5
        Sunday     // 6
    }

    public class Date
    {
        private int _day;
        private int _month;
        private int _year;

        public int Day
        {
            get => _day;
            set { _day = value; ValidateDate(); }
        }

        public int Month
        {
            get => _month;
            set { _month = value; ValidateDate(); }
        }

        public int Year
        {
            get => _year;
            set { _year = value; ValidateDate(); }
        }

        public WeekDay DayOfWeek => CalculateDayOfWeek();

        public Date(int day, int month, int year)
        {
            _day = day;
            _month = month;
            _year = year;
            ValidateDate();
        }

        private void ValidateDate()
        {
            if (_year < 1 || _year > 9999)
                throw new ArgumentException("Некорректный год.");
            if (_month < 1 || _month > 12)
                throw new ArgumentException("Некорректный месяц.");
            int daysInMonth = GetDaysInMonth(_month, _year);
            if (_day < 1 || _day > daysInMonth)
                throw new ArgumentException($"Некорректный день для месяца {_month}.");
        }

        public int GetDaysInMonth(int month, int year)
        {
            int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            if (month == 2 && IsLeapYear(year)) return 29;
            return days[month - 1];
        }

        private bool IsLeapYear(int year) =>
            (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);

        private WeekDay CalculateDayOfWeek()
        {
            int m = _month, y = _year;
            if (m < 3) { m += 12; y -= 1; }
            int k = y % 100, j = y / 100;
            int h = (_day + (13 * (m + 1)) / 5 + k + k / 4 + j / 4 + 5 * j) % 7;
            return (WeekDay)((h + 5) % 7);
        }

        /// <summary>
        /// Возвращает название дня недели на русском языке
        /// </summary>
        public string GetRussianDayName()
        {
            return DayOfWeek switch
            {
                WeekDay.Monday => "Понедельник",
                WeekDay.Tuesday => "Вторник",
                WeekDay.Wednesday => "Среда",
                WeekDay.Thursday => "Четверг",
                WeekDay.Friday => "Пятница",
                WeekDay.Saturday => "Суббота",
                WeekDay.Sunday => "Воскресенье",
                _ => "Неизвестно"
            };
        }

        public void AddDays(int days)
        {
            if (days < 0) throw new ArgumentException("Дни не могут быть отрицательными.");
            var temp = new DateTime(_year, _month, _day).AddDays(days);
            _year = temp.Year; _month = temp.Month; _day = temp.Day;
            ValidateDate();
        }

        public void AddMonths(int months)
        {
            if (months < 0) throw new ArgumentException("Месяцы не могут быть отрицательными.");
            var temp = new DateTime(_year, _month, _day).AddMonths(months);
            _year = temp.Year; _month = temp.Month; _day = temp.Day;
            ValidateDate();
        }

        public void AddYears(int years)
        {
            if (years < 0) throw new ArgumentException("Годы не могут быть отрицательными.");
            var temp = new DateTime(_year, _month, _day).AddYears(years);
            _year = temp.Year; _month = temp.Month; _day = temp.Day;
            ValidateDate();
        }

        public override string ToString() =>
            $"{_day:D2}.{_month:D2}.{_year} ({GetRussianDayName()})";
    }
}