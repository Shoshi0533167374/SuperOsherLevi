namespace SuperMarket.Models
{
    internal class Inventory
    {
        private readonly object _sync = new ();

        private int _available;
        private int _committed;

        public int Available
        {
            get { lock (_sync) return _available; }
        }

        public int Committed
        {
            get { lock (_sync) return _committed; }
        }

        public int OnHand
        {
            get { lock (_sync) return _available + _committed; }
        }

        public Inventory(int available)
        {
            _available = available;
        }

        public bool HasAvailable(int quantity)
        {
            lock (_sync)
            {
                return _available >= quantity;
            }
        }

        public void Commit(int quantity)
        {
            lock (_sync)
            {
                if (_available < quantity)
                    throw new InvalidOperationException("Not enough inventory");

                _available -= quantity;
                _committed += quantity;
            }
        }


        public void Release(int quantity)
        {
            lock (_sync)
            {
                if (_committed < quantity)
                    throw new InvalidOperationException("Not enough committed inventory");

                _committed -= quantity;
                _available += quantity;
            }
        }

        public void Sell(int quantity)
        {
            lock (_sync)
            {
                if (_committed < quantity)
                    throw new InvalidOperationException("Not enough committed inventory");

                _committed -= quantity;
            }
        }

        public bool IsEmpty()
        {
            lock (_sync)
            {
                return _available == 0 && _committed == 0;
            }
        }
    }
}
