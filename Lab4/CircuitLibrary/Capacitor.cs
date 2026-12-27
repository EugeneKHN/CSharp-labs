using System.Numerics;

namespace CircuitLibrary
{
    public class Capacitor : CircuitElement
    {
        public Capacitor(string name, double capacitance) : base(name, capacitance)
        {
        }

        public override string TypeName
        {
            get { return "конденсатор"; }
        }

        public override string Unit
        {
            get { return "мкФ"; }
        }

        public override string Formula
        {
            get { return "Z = -j / (2πfC)"; }
        }

        public override Complex GetImpedance(double frequency)
        {
            double w = GetAngularFrequency(frequency);
            double capacitance = Value * 1e-6;
            return new Complex(0, -1 / (w * capacitance));
        }
    }
}
