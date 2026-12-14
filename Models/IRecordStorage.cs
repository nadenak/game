namespace Game.Models
{
    public interface IRecordStorage
    {
        int Load();

        void Save(int record);
    }
}
