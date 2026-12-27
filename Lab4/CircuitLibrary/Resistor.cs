using System.Numerics;

namespace CircuitLibrary
{
    public class Resistor : CircuitElement
    {
        public Resistor(string name, double resistance) : base(name, resistance)
        {
        }

        public override string TypeName
        {
            get { return "резистор"; }
        }

        public override string Unit
        {
            get { return "Ом"; }
        }

        public override string Formula
        {
            get { return "Z = R"; }
        }

        public override Complex GetImpedance(double frequency)
        {
            GetAngularFrequency(frequency);
            return new Complex(Value, 0);
        }
    }
}
