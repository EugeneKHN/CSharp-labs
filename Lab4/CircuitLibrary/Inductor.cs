using System.Numerics;

namespace CircuitLibrary
{
    public class Inductor : CircuitElement
    {
        public Inductor(string name, double inductance) : base(name, inductance)
        {
        }

        public override string TypeName
        {
            get { return "котушка"; }
        }

        public override string Unit
        {
            get { return "мГн"; }
        }

        public override string Formula
        {
            get { return "Z = j2πfL"; }
        }

        public override Complex GetImpedance(double frequency)
        {
            double w = GetAngularFrequency(frequency);
            double inductance = Value * 1e-3;
            return new Complex(0, w * inductance);
        }
    }
}
