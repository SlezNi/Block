using BlockChainP34.Models;
using BlockChainP34.Service;

namespace BlockChainP34.Service
{
    public class BlockchainExplorer
    {
        private BlockChainService _blockchain;

        public BlockchainExplorer(BlockChainService blockchain)
        {
            _blockchain = blockchain;
        }

        public decimal GetTotalVolume()
        {
            decimal _sum = 0;

            foreach (var _block in _blockchain.Chain)
            {
                foreach (var _transaction in _block.Transactions)
                {
                    _sum += _transaction.Amount;
                }
            }

            return _sum;
        }

        public Transaction? GetLargestTransaction()
        {
            Transaction? _largest = null;

            foreach (var _block in _blockchain.Chain)
            {
                foreach (var _transaction in _block.Transactions)
                {
                    if (_largest == null || _transaction.Amount > _largest.Amount)
                    {
                        _largest = _transaction;
                    }
                }
            }

            return _largest;
        }

        public List<Transaction> GetAddressHistory(string address)
        {
            List<Transaction> _history = new List<Transaction>();

            foreach (var _block in _blockchain.Chain)
            {
                foreach (var _transaction in _block.Transactions)
                {
                    if (_transaction.From == address || _transaction.To == address)
                    {
                        _history.Add(_transaction);
                    }
                }
            }

            return _history;
        }
    }
}
