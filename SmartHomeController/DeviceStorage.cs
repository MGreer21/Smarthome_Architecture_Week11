using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {
        private string filepath;
        public string FilePath
        {
            get { return filepath; }
            set { filepath = value; }
        }

        // Parameterised constructor
        public DeviceStorage(string csv_filepath)
        {
            this.FilePath = csv_filepath;
        }

        public bool FileExists()
        {
            return File.Exists(filepath);
        }

        public List<SmartDevice> Load()
        {
            List<SmartDevice> devices = new List<SmartDevice>();
            string[] lines = File.ReadAllLines(FilePath);

            foreeach (string line in lines)
                {
                devices.Add(FromCsv(line));
                }

            return devices;
        }


        private SmartDevice 

    }
}
