namespace DiplomMagistrProject.Application.Services.RAM.RAMType
{
    public class RAMTypeDTO
    {
        public int ID { get; }
        public string Name { get; }
        public double ScoreOne { get; }
        public double ScoreTwo { get; }
        public double ScoreThree { get; }
        public double ScoreFour { get; }
        public double ScoreFive { get; }

        public RAMTypeDTO(int iD, string name, double scoreOne, double scoreTwo, double scoreThree, double scoreFour, double scoreFive)
        {
            ID = iD;
            Name = name;
            ScoreOne = scoreOne;
            ScoreTwo = scoreTwo;
            ScoreThree = scoreThree;
            ScoreFour = scoreFour;
            ScoreFive = scoreFive;
        }

    }
}
