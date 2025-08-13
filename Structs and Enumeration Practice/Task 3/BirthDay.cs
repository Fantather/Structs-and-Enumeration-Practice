using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Задание 3
// Создайте структуру «День рожденья»
// Определите внутри неё необходимые поля и методы

// Реализуйте следующую функциональность:
// ■ Установка даты дня рожденья;
// ■ Определение дня недели, когда родился человек;
// ■ Определение дня недели в указанном году, когда будет день рожденья у человека

// Например, у человека день рожденья 1 апреля и нам нужно узнать какой это будет день в 2025 году
// Правильный ответ: вторник

// ■ Определение количества дней до дня рожденья

namespace Structs_and_Enumeration_Practice.Task_3
{
    internal struct BirthDay(DateTime date)
    {
        public DateTime Date { get; set; } = date;


        public void SetDate(DateTime date) => Date = date;

        public readonly string ReturnDayOfWeek()
        {
            return Date.DayOfWeek.ToString();
        }
        public readonly string ReturnDayOfWeek(int targetYear)
        {
            DateTime date = new(targetYear, Date.Month, Date.Day);
            return date.DayOfWeek.ToString();
        }

        public readonly int DaysUntilNextBirthday()
        {
            DateTime today = DateTime.Today;
            DateTime nextBirthDay = new (today.Year, Date.Month, Date.Day);

            if(nextBirthDay <  today)
                nextBirthDay.AddYears(1);

            return (nextBirthDay -  today).Days;
        }
    }
}
