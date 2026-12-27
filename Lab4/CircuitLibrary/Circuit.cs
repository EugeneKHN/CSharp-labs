using System;
using System.Collections.Generic;
using System.Numerics;

namespace CircuitLibrary
{
    public class Circuit
    {
        private readonly List<CircuitElement> elements =
            new List<CircuitElement>();

        public int Count
        {
            get { return elements.Count; }
        }

        public CircuitElement this[int index]
        {
            get
            {
                CheckIndex(index);
                return elements[index];
            }
        }

        public void Add(CircuitElement element)
        {
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element));
            }
            elements.Add(element);
        }

        public void RemoveAt(int index)
        {
            CheckIndex(index);
            elements.RemoveAt(index);
        }

        public Complex GetSeriesImpedance(double frequency)
        {
            CheckNotEmpty();
            Complex sum = Complex.Zero;
            foreach (CircuitElement element in elements)
            {
                sum += element.GetImpedance(frequency);
            }
            return sum;
        }

        public Complex GetParallelImpedance(double frequency)
        {
            CheckNotEmpty();
            Complex sum = Complex.Zero;
            foreach (CircuitElement element in elements)
            {
                sum += 1 / element.GetImpedance(frequency);
            }
            if (sum == Complex.Zero)
            {
                throw new InvalidOperationException(
                    "Резонанс: опір кола нескінченний.");
            }
            return 1 / sum;
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= elements.Count)
            {
                throw new ArgumentException("Спочатку виберіть елемент у списку.");
            }
        }

        private void CheckNotEmpty()
        {
            if (elements.Count == 0)
            {
                throw new InvalidOperationException("У колі немає елементів.");
            }
        }
    }
}
