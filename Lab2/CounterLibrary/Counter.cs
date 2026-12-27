using System;
using System.Globalization;

namespace CounterLibrary
{
    public class Counter
    {
        private double min;
        private double max;
        private double current;
        private double step;

        public Counter() : this(0, 100, 0, 1)
        {
        }

        public Counter(double min, double max, double current, double step)
        {
            CheckData(min, max, current, step);
            this.min = min;
            this.max = max;
            this.current = current;
            this.step = step;
        }

        public Counter(double current) : this(0, 100, current, 1)
        {
        }

        public Counter(Counter other)
            : this(other.min, other.max, other.current, other.step)
        {
        }

        public double Min
        {
            get { return min; }
            set
            {
                CheckData(value, max, current, step);
                min = value;
            }
        }

        public double Max
        {
            get { return max; }
            set
            {
                CheckData(min, value, current, step);
                max = value;
            }
        }

        public double Current
        {
            get { return current; }
            set
            {
                CheckData(min, max, value, step);
                current = value;
            }
        }

        public double Step
        {
            get { return step; }
            set
            {
                CheckData(min, max, current, value);
                step = value;
            }
        }

        public void Input()
        {
            double newMin = ReadNumber("Мінімальне значення: ");
            double newMax = ReadNumber("Максимальне значення: ");
            double newCurrent = ReadNumber("Поточне значення: ");
            double newStep = ReadNumber("Крок збільшення: ");

            CheckData(newMin, newMax, newCurrent, newStep);
            min = newMin;
            max = newMax;
            current = newCurrent;
            step = newStep;
        }

        public override string ToString()
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0} (межі [{1}; {2}], крок {3})",
                current, min, max, step);
        }

        public static Counter operator +(Counter counter, double number)
        {
            return new Counter(
                counter.min, counter.max,
                counter.current + number, counter.step);
        }

        public static Counter operator +(double number, Counter counter)
        {
            return counter + number;
        }

        public static Counter operator -(Counter counter, double number)
        {
            return counter + (-number);
        }

        public static Counter operator ++(Counter counter)
        {
            return counter + counter.step;
        }

        public static Counter operator --(Counter counter)
        {
            return counter - counter.step;
        }

        public static bool operator true(Counter counter)
        {
            return counter.current + counter.step <= counter.max;
        }

        public static bool operator false(Counter counter)
        {
            return counter.current + counter.step > counter.max;
        }

        public static implicit operator double(Counter counter)
        {
            return counter.current;
        }

        public static explicit operator Counter(double number)
        {
            return new Counter(number);
        }

        public static bool operator ==(Counter a, Counter b)
        {
            if (ReferenceEquals(a, b))
            {
                return true;
            }
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
            {
                return false;
            }
            return a.min == b.min && a.max == b.max &&
                   a.current == b.current && a.step == b.step;
        }

        public static bool operator !=(Counter a, Counter b)
        {
            return !(a == b);
        }

        public static bool operator >(Counter a, Counter b)
        {
            return a.current > b.current;
        }

        public static bool operator <(Counter a, Counter b)
        {
            return a.current < b.current;
        }

        public override bool Equals(object obj)
        {
            return this == (obj as Counter);
        }

        public override int GetHashCode()
        {
            return Tuple.Create(min, max, current, step).GetHashCode();
        }

        private static void CheckData(
            double min, double max, double current, double step)
        {
            if (!(min <= max))
            {
                throw new ArgumentException(
                    "Мінімальне значення більше за максимальне.");
            }
            if (!(step > 0))
            {
                throw new ArgumentException("Крок має бути додатним.");
            }
            if (!(current >= min && current <= max))
            {
                throw new ArgumentException(
                    "Поточне значення виходить за межі лічильника.");
            }
        }

        private static double ReadNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string text = Console.ReadLine() ?? "0";
                double number;
                if (double.TryParse(text.Replace(',', '.'),
                    NumberStyles.Float, CultureInfo.InvariantCulture,
                    out number))
                {
                    return number;
                }
                Console.WriteLine("Це не число, спробуйте ще раз.");
            }
        }
    }
}
