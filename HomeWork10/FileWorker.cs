using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork10
{
    abstract class FileWorker
    {
        public string? FileType { get; set; }
        public abstract void Read(string filePath);
        public abstract void Write(string filePath, string content);
        public abstract void Delete(string filePath);
        public abstract void Edit(string sourcePath, string destinationPath);

    }
}
