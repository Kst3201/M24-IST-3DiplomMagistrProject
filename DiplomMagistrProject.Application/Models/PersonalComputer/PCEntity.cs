using DiplomMagistrProject.Application.Models.Components.CPU;
using DiplomMagistrProject.Application.Models.Components.Drives;
using DiplomMagistrProject.Application.Models.Components.Motherboard;
using DiplomMagistrProject.Application.Models.Components.RAMs;
using DiplomMagistrProject.Application.Models.Components.VideoCards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiplomMagistrProject.Application.Models.PersonalComputer
{
    public class PCEntity
    {
        public int ID { get; set; }
        public int CPUID { get; set; }
        public CPUEntity CPU { get; set; } = null!;
        public int MotherboardID { get; set; }
        public MotherboardEntity Motherboard { get; set; } = null!;
        public int DriveID { get; set; }
        public DriveEntity Drive { get; set; } = null!;
        public int RAMID { get; set; }
        public RAMEntity RAM { get; set; } = null!;
        public int VideoCardID { get; set; }
        public VideoCardEntity VideoCard { get; set; } = null!;
        public int HistoryPCID { get; set; }
        public HistoryPCEntity HistoryPC { get; set; } = null!;
    }
}
