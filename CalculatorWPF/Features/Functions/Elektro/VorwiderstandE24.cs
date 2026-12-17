namespace System.Windows.Calculator
{
    [Formula("Elektro", "VorwiderstandE24", "(Number)", "VorwiderstandE24()", "VorwiderstandE24(500)", "Die Funktion ermittelt aus dem berechneten Vorwiederstand den nächstmöglichen E24-Wert (in Ω)")]

    public sealed class VorwiderstandE24 : ICalculatorFunction
    {
        public string Name => "VorwiderstandE24";

        public int ParameterCount => 1;

        public CalculatorValue Execute(params CalculatorValue[] parameters)
        {
            if (parameters.Length != 1)
            {
                throw new ArgumentException("VorwiderstandE24 erwartet genau einen Parameter.");
            }

            if (!parameters[0].IsNumber)
            {
                throw new EvaluationException("VorwiderstandE24 erwartet einen numerischen Parameter (Eingangsspannung).");
            }

            double ohmWert = parameters[0].AsNumber();

            if (ohmWert <= 0)
            {
                throw new EvaluationException("Der Widerstand darf nicht negativ oder '0' sein.");
            }


            return ResistorHelper.GetNextHigherE24(ohmWert);
        }

        private class ResistorHelper
        {
            private static readonly double[] E24BaseValues = { 1.0, 1.1, 1.2, 1.3, 1.5, 1.6, 1.8, 2.0, 2.2, 2.4, 2.7, 3.0, 3.3, 3.6, 3.9, 4.3, 4.7, 5.1, 5.6, 6.2, 6.8, 7.5, 8.2, 9.1 };

            public static double GetNextHigherE24(double targetResistance)
            {
                if (targetResistance <= 0)
                    throw new ArgumentOutOfRangeException(nameof(targetResistance), "Widerstand muss größer als 0 sein.");

                // 1. Zehnerpotenz (Dekade) bestimmen (z.B. 500 -> 10^2 = 100)
                int exponent = (int)Math.Floor(Math.Log10(targetResistance));
                double multiplier = Math.Pow(10, exponent);

                // 2. Wert auf Bereich 1.0 bis <10.0 normalisieren (z.B. 500 / 100 = 5.0)
                double normalized = (targetResistance / multiplier) - 1e-9;

                // 3. Passenden Basiswert aus der E24-Liste suchen
                foreach (double baseVal in E24BaseValues)
                {
                    if (baseVal >= normalized)
                    {
                        return Math.Round(baseVal * multiplier, 6);
                    }
                }

                // 4. Falls Wert > 9.1 (z.B. 950 -> normalized 9.5), in die nächste Dekade springen (1.0 * 1000)
                return Math.Round(1.0 * multiplier * 10, 6);
            }
        }
    }
}
