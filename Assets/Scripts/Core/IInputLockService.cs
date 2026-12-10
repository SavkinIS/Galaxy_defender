namespace Core
{
    public interface IInputLockService
    {
        bool IsLocked { get; }

        void Lock(object owner);

        void Unlock(object owner);

        void UnlockAll();
    }
}
