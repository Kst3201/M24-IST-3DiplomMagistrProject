namespace DiplomMagistrProject.Application.Services.RAM
{
    public class RAMTypeDTO
    {
        public int ID { get; }
        public string Name { get; }
        public int ScoreOne { get; }
        public int ScoreTwo { get; }
        public int ScoreThree { get; }
        public int ScoreFour { get; }
        public int ScoreFive { get; }

        public RAMTypeDTO(int iD, string name, int scoreOne, int scoreTwo, int scoreThree, int scoreFour, int scoreFive)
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
