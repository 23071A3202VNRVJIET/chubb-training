using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    interface IFileStorage
    {
        void Save(string fileName);
        void Delete(string fileName);
    }

    class LocalFileStorage : IFileStorage
    {
        public void Save(string fileName) => Console.WriteLine($"[Local] Saved '{fileName}' to disk.");
        public void Delete(string fileName) => Console.WriteLine($"[Local] Deleted '{fileName}' from disk.");
    }

    class AzureFileStorage : IFileStorage
    {
        public void Save(string fileName) => Console.WriteLine($"[Azure] Uploaded '{fileName}' to Azure Blob Storage.");
        public void Delete(string fileName) => Console.WriteLine($"[Azure] Deleted '{fileName}' from Azure Blob Storage.");
    }

    class AwsFileStorage : IFileStorage
    {
        public void Save(string fileName) => Console.WriteLine($"[AWS] Uploaded '{fileName}' to Amazon S3.");
        public void Delete(string fileName) => Console.WriteLine($"[AWS] Deleted '{fileName}' from Amazon S3.");
    }

    class FileManager
    {
        // Overload 1: Save a single file
        public void Upload(IFileStorage storage, string fileName)
        {
            storage.Save(fileName);
        }

        // Overload 2: Save multiple files
        public void Upload(IFileStorage storage, string[] fileNames)
        {
            foreach (string file in fileNames)
            {
                storage.Save(file);
            }
        }
    }
