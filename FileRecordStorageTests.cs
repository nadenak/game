using System;
using System.IO;
using Game.Models;
using NUnit.Framework;

namespace Game.Tests
{
    [TestFixture]
    public class FileRecordStorageTests
    {
        private string path;
        private FileRecordStorage storage;

        [SetUp]
        public void SetUp()
        {
            path = Path.Combine(Path.GetTempPath(), $"record_test_{Guid.NewGuid()}.txt");
            storage = new FileRecordStorage(path);
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(path))
                File.Delete(path);
        }

        [Test]
        public void ShouldLoadSavedRecord()
        {
            storage.Save(42);

            Assert.That(storage.Load(), Is.EqualTo(42));
        }

        [Test]
        public void ShouldReturnZeroWhenFileIsMissing()
        {
            Assert.That(storage.Load(), Is.EqualTo(0));
        }

        [Test]
        public void ShouldReturnZeroWhenFileIsBroken()
        {
            File.WriteAllText(path, "abc");
            Assert.That(storage.Load(), Is.EqualTo(0));

            File.WriteAllText(path, "-5");
            Assert.That(storage.Load(), Is.EqualTo(0));
        }
    }
}
