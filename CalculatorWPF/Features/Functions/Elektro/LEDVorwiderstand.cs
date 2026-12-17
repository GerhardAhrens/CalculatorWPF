namespace System.Windows.Calculator
{
    [Formula("Elektro", "LEDVorwiderstand", "(Number;Number;Number)", "LEDVorwiderstand(;;)", "Ampere(12;2;0,02)", "Die Funktion berechet den Vorwiderstand (in Ω) aus Eingangsdpannung (V), der Betriebsspannung (V) der LED die Stromstärke (Helligkeits in mA); LEDVorwiderstand(12;2;0,02) → 500 Ω")]

    public sealed class LEDVorwiderstand : ICalculatorFunction
    {
        public string Name => "LEDVorwiderstand";

        public int ParameterCount => 3;

        public CalculatorValue Execute(params CalculatorValue[] parameters)
        {
            if (parameters.Length != 3)
            {
                throw new ArgumentException("LEDVorwiderstand erwartet genau drei Parameter.");
            }

            if (!parameters[0].IsNumber)
            {
                throw new EvaluationException("LEDVorwiderstand erwartet einen numerischen Parameter (Eingangsspannung).");
            }

            if (!parameters[1].IsNumber)
            {
                throw new EvaluationException("LEDVorwiderstand erwartet einen numerischen Parameter (Betriebsspannung).");
            }

            if (!parameters[2].IsNumber)
            {
                throw new EvaluationException("LEDVorwiderstand erwartet einen numerischen Parameter (Stromstärke in A).");
            }

            double eingangsV = parameters[0].AsNumber();
            double betriebsV = parameters[1].AsNumber();
            double stromstaerke = parameters[2].AsNumber();

            if (eingangsV <= 0)
            {
                throw new EvaluationException("Die Eingangsspannung darf nicht negativ oder '0' sein.");
            }

            if (betriebsV <= 0)
            {
                throw new EvaluationException("Die Betriebsspannung (der LED) darf nicht negativ oder '0' sein.");
            }

            if (stromstaerke <= 0)
            {
                throw new EvaluationException("Die Stromstärke (der LED Helligkeit) darf nicht negativ oder '0' sein.");
            }

            return (eingangsV - (betriebsV)) / stromstaerke;
        }
    }
}
