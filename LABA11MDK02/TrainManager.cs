using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace LABA11MDK02
{
    public class TrainManager
    {
        private List<Train> trains = new List<Train>();

        public void AddTrain(Train train)
        {
            trains.Add(train);
        }

        public void SortByNumber()
        {
            trains.Sort((a, b) => a.TrainNumber.CompareTo(b.TrainNumber));
        }

        public void SortByDestination()
        {
            trains.Sort((a, b) => a.Destination.CompareTo(b.Destination));
        }

        public Train FindByNumber(int number)
        {
            return trains.Find(t => t.TrainNumber == number);
        }

        public List<Train> GetAllTrains()
        {
            return trains;
        }

        public void SaveToFile(string filePath)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(fs, trains); 
            }
        }

        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath)) return; 

            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                var loadedTrains = (List<Train>)formatter.Deserialize(fs); 
                trains.AddRange(loadedTrains); 
            }
        }
    }
}
