using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABA11MDK02
{
    [Serializable]
    public class Train
    {
        public string Destination { get; set; } 
        public int TrainNumber { get; set; } 
        public DateTime DepartureTime { get; set; } 

        public Train(string destination, int trainNumber, DateTime departureTime)
        {
            Destination = destination;
            TrainNumber = trainNumber;
            DepartureTime = departureTime;
        }

        public override string ToString()
        {
            return $"№{TrainNumber} | {Destination} | {DepartureTime.ToShortTimeString()}";
        }
    }
}
