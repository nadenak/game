using Game.Models;

namespace Game.Tests
{
    internal class FakeRecordStorage : IRecordStorage
    {
        public int Record { get; set; }

        public int SaveCount { get; private set; }

        public int Load()
        {
            return Record;
        }

        public void Save(int record)
        {
            Record = record;
            SaveCount++;
        }
    }
}
