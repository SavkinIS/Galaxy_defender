using System.Collections.Generic;

namespace Core
{
    public sealed class InputLockService : IInputLockService
    {
        private readonly HashSet<object> _owners = new HashSet<object>();

        public bool IsLocked => _owners.Count > 0;

        public void Lock(object owner)
        {
            if (owner == null)
                return;

            _owners.Add(owner);
        }

        public void Unlock(object owner)
        {
            if (owner == null)
                return;

            _owners.Remove(owner);
        }

        public void UnlockAll()
        {
            _owners.Clear();
        }
    }
}
