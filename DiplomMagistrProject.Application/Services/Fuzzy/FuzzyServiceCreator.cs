namespace DiplomMagistrProject.Application.Services.Fuzzy
{
    public class FuzzyServiceCreator
    {
        public enum FuzzyServiceType
        {
            Native
        }

        public FuzzyServiceCreator() { }

        public IFuzzyService<int> CreateInt(FuzzyServiceType type)
        {
            switch (type)
            {
                case FuzzyServiceType.Native:
                    {
                        return new FuzzyIntService();
                    }
                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }

        public IFuzzyService<double> CreateDouble(FuzzyServiceType type)
        {
            switch (type)
            {
                case FuzzyServiceType.Native:
                    {
                        return new FuzzyDoubleService();
                    }
                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }
    }
}
