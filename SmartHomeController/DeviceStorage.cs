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
    }
}