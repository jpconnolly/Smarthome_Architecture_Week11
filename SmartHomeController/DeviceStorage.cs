using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {
        private string filePath;

        public string FilePath
        {
            get { return filePath; }
            set { filePath = value; }
        }
        public DeviceStorage(string csv_filePath)
        {
            this.filePath = filePath;
        }

        public bool FileExists()
        {
            return System.IO.File.Exists(filePath);
        }

    }
}
