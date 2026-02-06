import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { apiClient } from '../api/client';

type Account = {
  id: string;
  accountNumber: string;
  balance: number;
};

const DashboardPage: React.FC = () => {
  const [accounts, setAccounts] = useState<Account[]>([]);
  const [error, setError] = useState<string | null>(null);

  const loadAccounts = async () => {
    try {
      const res = await apiClient.get<Account[]>('/accounts');
      setAccounts(res.data);
    } catch (err: any) {
      setError(err.message ?? 'Failed to load accounts');
    }
  };

  useEffect(() => {
    void loadAccounts();
  }, []);

  return (
    <div style={{ maxWidth: 800, margin: '2rem auto' }}>
      <h1>Dashboard</h1>
      {error && <div style={{ color: 'red' }}>{error}</div>}

      <button onClick={loadAccounts}>Refresh</button>

      <h2 style={{ marginTop: 24 }}>My Accounts</h2>
      {accounts.length === 0 ? (
        <p>No accounts yet.</p>
      ) : (
        <table width="100%" border={1} cellPadding={8}>
          <thead>
            <tr>
              <th>Account Number</th>
              <th>Balance</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {accounts.map((a) => (
              <tr key={a.id}>
                <td>{a.accountNumber}</td>
                <td>{a.balance.toFixed(2)}</td>
                <td>
                  <Link to={`/transfer?from=${a.id}`}>Transfer</Link>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
};

export default DashboardPage;

