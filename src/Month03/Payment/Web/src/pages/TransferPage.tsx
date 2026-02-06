import React, { useEffect, useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { apiClient } from '../api/client';

type Account = {
  id: string;
  accountNumber: string;
  balance: number;
};

const useQuery = () => new URLSearchParams(useLocation().search);

const TransferPage: React.FC = () => {
  const query = useQuery();
  const navigate = useNavigate();

  const [accounts, setAccounts] = useState<Account[]>([]);
  const [fromAccountId, setFromAccountId] = useState<string | undefined>(query.get('from') ?? undefined);
  const [toAccountId, setToAccountId] = useState<string | undefined>(undefined);
  const [amount, setAmount] = useState<number>(0);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    const loadAccounts = async () => {
      try {
        const res = await apiClient.get<Account[]>('/accounts');
        setAccounts(res.data);
      } catch (err: any) {
        setError(err.message ?? 'Failed to load accounts');
      }
    };
    void loadAccounts();
  }, []);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!fromAccountId || !toAccountId || amount <= 0) {
      setError('Please fill all fields and amount > 0');
      return;
    }

    setLoading(true);
    setError(null);
    setSuccess(null);

    try {
      await apiClient.post('/transfer', {
        fromAccountId,
        toAccountId,
        amount,
      });
      setSuccess('Transfer completed successfully.');
      setAmount(0);
      setTimeout(() => navigate('/'), 1500);
    } catch (err: any) {
      setError(err.message ?? 'Transfer failed');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div style={{ maxWidth: 500, margin: '2rem auto' }}>
      <h1>Transfer</h1>
      <form onSubmit={handleSubmit}>
        <div style={{ marginBottom: 12 }}>
          <label>From Account</label>
          <select
            value={fromAccountId ?? ''}
            onChange={(e) => setFromAccountId(e.target.value)}
            required
          >
            <option value="">Select account</option>
            {accounts.map((a) => (
              <option key={a.id} value={a.id}>
                {a.accountNumber} ({a.balance.toFixed(2)})
              </option>
            ))}
          </select>
        </div>

        <div style={{ marginBottom: 12 }}>
          <label>To Account</label>
          <select
            value={toAccountId ?? ''}
            onChange={(e) => setToAccountId(e.target.value)}
            required
          >
            <option value="">Select account</option>
            {accounts.map((a) => (
              <option key={a.id} value={a.id}>
                {a.accountNumber} ({a.balance.toFixed(2)})
              </option>
            ))}
          </select>
        </div>

        <div style={{ marginBottom: 12 }}>
          <label>Amount</label>
          <input
            type="number"
            min={0.01}
            step={0.01}
            value={amount || ''}
            onChange={(e) => setAmount(parseFloat(e.target.value))}
            required
          />
        </div>

        {error && <div style={{ color: 'red', marginBottom: 8 }}>{error}</div>}
        {success && <div style={{ color: 'green', marginBottom: 8 }}>{success}</div>}

        <button type="submit" disabled={loading}>
          {loading ? 'Transferring...' : 'Transfer'}
        </button>
      </form>
    </div>
  );
};

export default TransferPage;

