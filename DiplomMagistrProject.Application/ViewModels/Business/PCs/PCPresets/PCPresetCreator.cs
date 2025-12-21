namespace DiplomMagistrProject.Application.ViewModels.Business.PCs.PCPresets
{
    public class PCPresetCreator
    {
        public enum Preset
        {
            Home = 0,
            Game,
            Office,
            Design
        }

        public IPCPreset Create(Preset preset)
        {
            switch (preset)
            {
                case Preset.Home:
                    {
                        return new PCPreset("Домашний", 0.8, 0.6, 0.7, 0.6, 0.75);
                    }
                case Preset.Game:
                    {
                        return new PCPreset("Игровой", 0.85, 0.55, 0.6, 1, 0.7);
                    }
                case Preset.Office:
                    {
                        return new PCPreset("Оффисный", 0.75, 0.6, 0.8, 0.2, 0.7);
                    }
                case Preset.Design:
                    {
                        return new PCPreset("Графический дизайн", 0.95, 0.65, 0.85, 0.9, 0.85);
                    }
                default:
                    return new PCPreset("Домашний", 0.8, 0.6, 0.7, 0.6, 0.75);
            }
        }

        public IEnumerable<IPCPreset> CreateAll()
        {
            List<IPCPreset> presets = new List<IPCPreset>();
            presets.Add(Create(Preset.Home));
            presets.Add(Create(Preset.Game));
            presets.Add(Create(Preset.Office));
            presets.Add(Create(Preset.Design));
            return presets;
        }
    }
}
