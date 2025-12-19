using DiplomMagistrProject.Application.Models;

namespace DiplomMagistrProject.Application.Services.Fuzzy.FuzzifyFunctions
{
    public class TriangleFuzzyFunction : IFuzzyFunction
    {
        private double _peak;
        private double _leftEdge;
        private double _rightEdge;

        public TriangleFuzzyFunction(double peak, double width)
        {
            _peak = peak;
            _leftEdge = _peak - width;
            _rightEdge = _peak + width;
        }

        public double Fuzzify(int value)
        {
            if (value <= _leftEdge || value >= _rightEdge) return 0;
            if (value <= _peak) return Math.Round((double)((value - _leftEdge) / (_peak - _leftEdge)), 3);
            return Math.Round((double)((_rightEdge - value) / (_rightEdge - _peak)), 3);
        }

        public double FuzzifyDouble(double value)
        {
            if (value <= _leftEdge || value >= _rightEdge) return 0;
            if (value <= _peak) return Math.Round((double)((value - _leftEdge) / (_peak - _leftEdge)), 3);
            return Math.Round((double)((_rightEdge - value) / (_rightEdge - _peak)), 3);
        }

    }
}
