using System;
using System.IO;

namespace Game.Models
{
    public class FileRecordStorage : IRecordStorage
    {
        private readonly string path;

        public FileRecordStorage()
            : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "record.txt"))
        {
        }

        public FileRecordStorage(string path)
        {
            this.path = path;
        }

        public int Load()
        {
            try
            {
                if (!File.Exists(path))
                {
                    return 0;
                }

                var isNumber = int.TryParse(File.ReadAllText(path).Trim(), out var record);
                return isNumber && record >= 0 ? record : 0;
            }
            catch (IOException)
            {
                return 0;
            }
            catch (UnauthorizedAccessException)
            {
                return 0;
            }
        }

        public void Save(int record)
        {
            try
            {
                File.WriteAllText(path, record.ToString());
            }
            catch (IOException)
            {
                // Файл не записался: игра продолжает работать без сохранения рекорда
            }
            catch (UnauthorizedAccessException)
            {
                // Нет прав на запись: игра продолжает работать без сохранения рекорда
            }
        }
    }
}
