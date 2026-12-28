using FakeMessenger.Services;
using System.IO;

namespace FakeMessenger.FileRepository
{
    abstract public class FileRepository
    {
        abstract public FileInfo SaveFile { get; set; }
        abstract public void Save(ICollectionMessenger messenger);
        abstract public void Load(ref ICollectionMessenger messenger);
    }
}
