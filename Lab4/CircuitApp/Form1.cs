using System;
using System.Globalization;
using System.Numerics;
using System.Windows.Forms;
using CircuitLibrary;

namespace CircuitApp
{
    public partial class Form1 : Form
    {
        private readonly Circuit circuit = new Circuit();

        public Form1()
        {
            InitializeComponent();
            typeComboBox.SelectedIndex = 0;
        }

        private void typeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] units = { "Ом", "мкФ", "мГн" };
            unitLabel.Text = units[typeComboBox.SelectedIndex];
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                CircuitElement element = CreateElement();
                circuit.Add(element);
                elementsListBox.Items.Add(element);
                elementsListBox.SelectedIndex = circuit.Count - 1;
                resultLabel.Text = "";
                nameTextBox.Clear();
                valueTextBox.Clear();
                nameTextBox.Focus();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void removeButton_Click(object sender, EventArgs e)
        {
            try
            {
                int index = elementsListBox.SelectedIndex;
                circuit.RemoveAt(index);
                elementsListBox.Items.RemoveAt(index);
                infoLabel.Text = "";
                resultLabel.Text = "";
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void elementsListBox_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            int index = elementsListBox.SelectedIndex;
            infoLabel.Text = index < 0 ? "" : circuit[index].GetInfo();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            try
            {
                double frequency = ReadNumber(frequencyTextBox, "Частота");
                Complex z = seriesRadioButton.Checked
                    ? circuit.GetSeriesImpedance(frequency)
                    : circuit.GetParallelImpedance(frequency);
                resultLabel.Text = FormatImpedance(z);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private CircuitElement CreateElement()
        {
            string name = nameTextBox.Text;
            double value = ReadNumber(valueTextBox, "Номінал");
            switch (typeComboBox.SelectedIndex)
            {
                case 0:
                    return new Resistor(name, value);
                case 1:
                    return new Capacitor(name, value);
                default:
                    return new Inductor(name, value);
            }
        }

        private static double ReadNumber(TextBox textBox, string fieldName)
        {
            double number;
            string text = textBox.Text.Trim().Replace(',', '.');
            if (!double.TryParse(text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out number))
            {
                throw new FormatException(fieldName + ": введіть число.");
            }
            return number;
        }

        private static string FormatImpedance(Complex z)
        {
            string sign = z.Imaginary < 0 ? "-" : "+";
            double angle = z.Phase * 180 / Math.PI;
            return string.Format(
                CultureInfo.InvariantCulture,
                "Z = {0:0.##} {1} j{2:0.##} Ом{5}" +
                "|Z| = {3:0.##} Ом{5}φ = {4:0.##}°",
                z.Real, sign, Math.Abs(z.Imaginary),
                z.Magnitude, angle, Environment.NewLine);
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
