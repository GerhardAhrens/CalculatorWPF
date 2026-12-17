namespace System.Windows.Calculator
{
    [Formula("Elektro", "VorwiderstandE12", "(Number)", "VorwiderstandE12()", "VorwiderstandE12(500)", "Die Funktion ermittelt aus dem berechneten Vorwiederstand den nächstmöglichen E12-Wert (in Ω)")]

    public sealed class VorwiderstandE12 : ICalculatorFunction
    {
        public string Name => "VorwiderstandE12";

        public int ParameterCount => 1;

        public CalculatorValue Execute(params CalculatorValue[] parameters)
        {
            if (parameters.Length != 1)
            {
                throw new ArgumentException("VorwiderstandE12 erwartet genau einen Parameter.");
            }

            if (!parameters[0].IsNumber)
            {
                throw new EvaluationException("VorwiderstandE12 erwartet einen numerischen Parameter (Eingangsspannung).");
            }

            double ohmWert = parameters[0].AsNumber();

            if (ohmWert <= 0)
            {
                throw new EvaluationException("Der Widerstand darf nicht negativ oder '0' sein.");
            }

            /*
                Dekade (Ω)	Werte in der E12-Reihe
                1 – 8,2 Ω	1,0 | 1,2 | 1,5 | 1,8 | 2,2 | 2,7 | 3,3 | 3,9 | 4,7 | 5,6 | 6,8 | 8,2
                10 – 82 Ω	10 | 12 | 15 | 18 | 22 | 27 | 33 | 39 | 47 | 56 | 68 | 82
                100 – 820 Ω	100 | 120 | 150 | 180 | 220 | 270 | 330 | 390 | 470 | 560 | 680 | 820
                1 – 8,2 kΩ	1,0k | 1,2k | 1,5k | 1,8k | 2,2k | 2,7k | 3,3k | 3,9k | 4,7k | 5,6k | 6,8k | 8,2k
                10 – 82 kΩ	10k | 12k | 15k | 18k | 22k | 27k | 33k | 39k | 47k | 56k | 68k | 82k
                100 – 820 kΩ	100k | 120k | 150k | 180k | 220k | 270k | 330k | 390k | 470k | 560k | 680k | 820k
                ab 1 MΩ	1,0M | 1,2M | 1,5M | 1,8M | 2,2M | 2,7M | 3,3M | 3,9M | 4,7M | 5,6M | 6,8M | 8,2M
             */

            return ResistorHelper.GetNextHigherE12(ohmWert);
        }

        private class ResistorHelper
        {
            private static readonly double[] E12BaseValues = {1.0, 1.2, 1.5, 1.8, 2.2, 2.7, 3.3, 3.9, 4.7, 5.6, 6.8, 8.2};

            public static double GetNextHigherE12(double targetResistance)
            {
                if (targetResistance <= 0)
                    throw new ArgumentOutOfRangeException(nameof(targetResistance), "Widerstand muss größer als 0 sein.");

                // 1. Zehnerpotenz (Dekade) bestimmen (z.B. für 500 -> log10(500) ≈ 2.69 -> floor = 2 -> 10^2 = 100)
                int exponent = (int)Math.Floor(Math.Log10(targetResistance));
                double multiplier = Math.Pow(10, exponent);

                // 2. Wert auf Bereich 1.0 bis <10.0 normalisieren (z.B. 500 / 100 = 5.0)
                // Kleiner Abzug (1e-9) verhindert Ungenauigkeiten bei Gleitkommazahlen (z.B. 1000 / 1000 = 1.0)
                double normalized = (targetResistance / multiplier) - 1e-9;

                // 3. Passenden Basiswert aus der E12-Liste suchen
                foreach (double baseVal in E12BaseValues)
                {
                    if (baseVal >= normalized)
                    {
                        return Math.Round(baseVal * multiplier, 6);
                    }
                }

                // 4. Falls Wert > 8.2 (z.B. 850 -> normalized 8.5), in die nächste Dekade springen (1.0 * 1000)
                return Math.Round(1.0 * multiplier * 10, 6);
            }
        }
    }
}
