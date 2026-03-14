using System.Threading;

namespace LockDemoApi.Services
{
    public class CounterService
    {
        private int _count = 0;
        private readonly object _lock = new object();

        //WITH LOCKS
        //public int Increment()
        //{
        //    lock (_lock)
        //    {
        //        _count++;
        //        return _count;
        //    }
        //}

        //SEE BEHAVIOR WITHOUT LOCKS IN PLACE
        public int Increment()
        {
            _count++;
            return _count;
        }


        //MODERN WAY TO DO IT - Use Interlocked      
        // public int Increment()
        //{
        //    return Interlocked.Increment(ref _count);
        //}
        public int GetCount()
        {
            return _count;
        }
    }
}