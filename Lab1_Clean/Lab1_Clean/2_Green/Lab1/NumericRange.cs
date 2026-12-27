using System;
using System.Globalization;

namespace Lab1
{
    /// <summary>
    /// Діапазон [Left; Right] на числовій прямій (межі включено).
    /// </summary>
    public class NumericRange
    {
        // ----- Дані класу -----
        private double left;
        private double right;

        // ----- Конструктори -----

        /// <summary>Конструктор за замовчуванням: діапазон [0; 0].</summary>
        public NumericRange() : this(0, 0)
        {
        }

        /// <summary>Конструктор з параметрами: діапазон [left; right].</summary>
        public NumericRange(double left, double right)
        {
            CheckBounds(left, right);
            this.left = left;
            this.right = right;
        }

        /// <summary>Конструктор перетворення: число x -> [x; x].</summary>
        public NumericRange(double point) : this(point, point)
        {
        }

        /// <summary>Конструктор копіювання.</summary>
        public NumericRange(NumericRange other)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }
            left = other.left;
            right = other.right;
        }

        // ----- Властивості -----

        /// <summary>Ліва межа діапазону.</summary>
        public double Left
        {
            get { return left; }
            set
            {
                CheckBounds(value, right);
                left = value;
            }
        }

        /// <summary>Права межа діапазону.</summary>
        public double Right
        {
            get { return right; }
            set
            {
                CheckBounds(left, value);
                right = value;
            }
        }

        // ----- Функції класу -----

        /// <summary>Порівняння двох діапазонів на рівність.</summary>
        public override bool Equals(object obj)
        {
            NumericRange other = obj as NumericRange;
            if (other == null)
            {
                return false;
            }
            return left == other.left && right == other.right;
        }

        /// <summary>Хеш-код, узгоджений з функцією Equals.</summary>
        public override int GetHashCode()
        {
            return left.GetHashCode() * 31 + right.GetHashCode();
        }

        /// <summary>Довжина діапазону.</summary>
        public double GetLength()
        {
            return right - left;
        }

        /// <summary>Перевірка, чи потрапляє число в діапазон.</summary>
        public bool Contains(double number)
        {
            if (double.IsNaN(number))
            {
                throw new ArgumentException(
                    "Аргумент має бути числом.", nameof(number));
            }
            return left <= number && number <= right;
        }

        /// <summary>Перевірка, чи перетинаються два діапазони.</summary>
        public bool Intersects(NumericRange other)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }
            return left <= other.right && other.left <= right;
        }

        /// <summary>Рядкове подання діапазону у вигляді "[left; right]".</summary>
        public override string ToString()
        {
            return string.Format(
                CultureInfo.InvariantCulture, "[{0}; {1}]", left, right);
        }

        // ----- Допоміжна функція -----

        // Перевіряє, що межі є скінченними числами і left <= right.
        private static void CheckBounds(double left, double right)
        {
            if (double.IsNaN(left) || double.IsInfinity(left) ||
                double.IsNaN(right) || double.IsInfinity(right))
            {
                throw new ArgumentException(
                    "Межі діапазону мають бути скінченними числами.");
            }
            if (left > right)
            {
                throw new ArgumentException(
                    "Ліва межа не може бути більшою за праву.");
            }
        }
    }
}
