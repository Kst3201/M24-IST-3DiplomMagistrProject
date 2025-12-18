namespace DiplomMagistrProject.Application.Services.Fuzzy
{
    public class FuzzyServiceCreator
    {
        public enum FuzzyServiceType
        {
            Native
        }

        public FuzzyServiceCreator() { }

        public IFuzzyService Create(FuzzyServiceType type)
        {
            switch (type)
            {
                case FuzzyServiceType.Native:
                    {
                        return new FuzzyService();
                    }
                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }
        }
    }
}
