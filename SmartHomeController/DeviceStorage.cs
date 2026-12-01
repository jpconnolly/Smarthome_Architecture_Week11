namespace SmartHomeController
{
    // Reads and writes the device file. It never talks to the user.
    public class DeviceStorage
    {
        private string filePath;
        public string FilePath
        {
            get { return filePath; }
        }
        public DeviceStorage(string filePath)
        {
            this.filePath = filePath;
        }
        public bool FileExists()
        {
            return File.Exists(filePath);
        }
        // more methods go here

        // LOAD: reads the file, and makes a device from every line
        public List<SmartDevice> Load()
        {
            List<SmartDevice> devices = new List<SmartDevice>();
            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                devices.Add(FromCsv(line));
            }
            return devices;
        }
        // Turns one line of the file into a device
        private SmartDevice FromCsv(string line)
        {
            string[] parts = line.Split(',');
            string type = parts[0];
            int id = int.Parse(parts[1]);
            string name = parts[2];
            bool on = bool.Parse(parts[3]);
            switch (type)
            {
                case "Light":
                    double brightness = double.Parse(parts[4]);
                    string colour = parts[5];
                    return new SmartLight(brightness, colour, id, name, on);
                case "Thermostat":
                    double current = double.Parse(parts[4]);
                    double target = double.Parse(parts[5]);
                    return new SmartThermostat(id, name, on, current, target);
                case "Speaker":
                    int volume = int.Parse(parts[4]);
                    bool playing = bool.Parse(parts[5]);
                    return new SmartSpeaker(volume, playing, id, name, on);
                case "Camera":
                    string resolution = parts[4];
                    bool recording = bool.Parse(parts[5]);
                    return new SmartSecurityCamera(id, name, on, resolution, recording);
                default:
                    throw new ArgumentException("Unknown device type: " + type);
            }

        }
        // ADD: puts one new line at the end of the file
        public void Add(SmartDevice device)
        {
            File.AppendAllLines(filePath, new string[] { device.ToCsv() });
        }
        // REMOVE: writes the file again, without the line of this device
        public void Remove(int deviceID)
        {
            string[] lines = File.ReadAllLines(filePath);
            List<string> keptLines = new List<string>();
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                int id = int.Parse(parts[1]);
                if (id != deviceID)
                {
                    keptLines.Add(line);
                }
            }
            File.WriteAllLines(filePath, keptLines);
        }
    }
}