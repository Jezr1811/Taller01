using System;

namespace Taller01
{
    public class Time
    {
        // Fields 
        private int _hour;
        private int _minute;
        private int _second;
        private int _millisecond;

        // Properties
        public int Hour { get => _hour; private set => _hour = value; }
        public int Minute { get => _minute; private set => _minute = value; }
        public int Second { get => _second; private set => _second = value; }
        public int Millisecond { get => _millisecond; private set => _millisecond = value; }

        // Constructor sin parámetros
        public Time() : this(0, 0, 0, 0) { }

        // Constructor con horas
        public Time(int hour) : this(hour, 0, 0, 0) { }

        // Constructor con horas y minutos
        public Time(int hour, int minute) : this(hour, minute, 0, 0) { }

        // Constructor con horas, minutos y segundos
        public Time(int hour, int minute, int second) : this(hour, minute, second, 0) { }

        // Constructor completo
        public Time(int hour, int minute, int second, int millisecond)
        {
            if (!ValidHour(hour))
                throw new ArgumentException($"The hour: {hour}, is not valid.");

            if (!ValidMinute(minute))
                throw new ArgumentException($"The minute: {minute}, is not valid.");

            if (!ValidSecond(second))
                throw new ArgumentException($"The second: {second}, is not valid.");

            if (!ValidMillisecond(millisecond))
                throw new ArgumentException($"The millisecond: {millisecond}, is not valid.");

            Hour = hour;
            Minute = minute;
            Second = second;
            Millisecond = millisecond;
        }

        // Métodos de validación
        private bool ValidHour(int hour) => hour >= 0 && hour <= 23;
        private bool ValidMinute(int minute) => minute >= 0 && minute <= 59;
        private bool ValidSecond(int second) => second >= 0 && second <= 59;
        private bool ValidMillisecond(int millisecond) => millisecond >= 0 && millisecond <= 999;

        // ToString
        public override string ToString()
        {
            int hour12 = Hour % 12;
            string tt = Hour < 12 ? "AM" : "PM";
            return $"{hour12:00}:{Minute:00}:{Second:00}.{Millisecond:000} {tt}";
        }

        public long ToMilliseconds()
        {
            return ((Hour * 60L * 60L * 1000L) +
                    (Minute * 60L * 1000L) +
                    (Second * 1000L) +
                    Millisecond);
        }

        public long ToSeconds() => ToMilliseconds() / 1000;

        public long ToMinutes() => ToSeconds() / 60;

        public Time Add(Time other)
        {
            int newMillisecond = Millisecond + other.Millisecond;
            int carrySecond = newMillisecond / 1000;
            newMillisecond %= 1000;

            int newSecond = Second + other.Second + carrySecond;
            int carryMinute = newSecond / 60;
            newSecond %= 60;

            int newMinute = Minute + other.Minute + carryMinute;
            int carryHour = newMinute / 60;
            newMinute %= 60;

            int newHour = Hour + other.Hour + carryHour;
            newHour %= 24;

            return new Time(newHour, newMinute, newSecond, newMillisecond);
        }

        public bool IsOtherDay(Time other)
        {
            int newMillisecond = Millisecond + other.Millisecond;
            int carrySecond = newMillisecond / 1000;

            int newSecond = Second + other.Second + carrySecond;
            int carryMinute = newSecond / 60;

            int newMinute = Minute + other.Minute + carryMinute;
            int carryHour = newMinute / 60;

            int newHour = Hour + other.Hour + carryHour;

            return newHour > 23;
        }
    }
}