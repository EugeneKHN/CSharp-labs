using System;
using System.Globalization;
using System.Numerics;

namespace CircuitLibrary
{
    public abstract class CircuitElement
    {
        private readonly string name;
        private readonly double value;

        protected CircuitElement(string name, double value)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Введіть назву елемента.");
            }
            if (!(value > 0) || double.IsInfinity(value))
            {
                throw new ArgumentException("Номінал має бути додатним числом.");
            }
            this.name = name.Trim();
            this.value = value;
        }

        public string Name
        {
            get { return name; }
        }

        public double Value
        {
            get { return value; }
        }

        public abstract string TypeName { get; }

        public abstract string Unit { get; }

        public abstract string Formula { get; }

        public abstract Complex GetImpedance(double frequency);

        public string GetInfo()
        {
            return "Назва: " + Name + Environment.NewLine +
                   "Тип: " + TypeName + Environment.NewLine +
                   "Номінал: " + GetNominal() + Environment.NewLine +
                   "Опір: " + Formula;
        }

        public override string ToString()
        {
            return Name + " - " + TypeName + ", " + GetNominal();
        }

        protected static double GetAngularFrequency(double frequency)
        {
            if (!(frequency > 0) || double.IsInfinity(frequency))
            {
                throw new ArgumentException("Частота має бути додатним числом.");
            }
            return 2 * Math.PI * frequency;
        }

        private string GetNominal()
        {
            return Value.ToString(CultureInfo.InvariantCulture) + " " + Unit;
        }
    }
}
