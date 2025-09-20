import React from 'react';
import {
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
  Chip,
} from '@mui/material';
import { Transaction } from '../types';

interface TransactionTableProps {
  transactions: Transaction[];
  loading?: boolean;
}

const TransactionTable: React.FC<TransactionTableProps> = ({ 
  transactions, 
  loading = false 
}) => {
  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleString();
  };

  const getActionColor = (action: string) => {
    switch (action.toLowerCase()) {
      case 'insert':
        return 'success';
      case 'update':
        return 'warning';
      case 'cancel':
        return 'error';
      default:
        return 'default';
    }
  };

  const getBuySellColor = (buySell: string) => {
    return buySell.toLowerCase() === 'buy' ? 'primary' : 'secondary';
  };

  if (loading) {
    return (
      <Paper sx={{ p: 2 }}>
        <Typography>Loading transactions...</Typography>
      </Paper>
    );
  }

  return (
    <Paper sx={{ width: '100%', overflow: 'hidden' }}>
      <Typography variant="h6" sx={{ p: 2 }}>
        Transaction History
      </Typography>
      <TableContainer sx={{ maxHeight: 440 }}>
        <Table stickyHeader>
          <TableHead>
            <TableRow>
              <TableCell>Transaction ID</TableCell>
              <TableCell>Trade ID</TableCell>
              <TableCell>Version</TableCell>
              <TableCell>Security Code</TableCell>
              <TableCell align="right">Quantity</TableCell>
              <TableCell>Action</TableCell>
              <TableCell>Buy/Sell</TableCell>
              <TableCell>Created At</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {transactions.length === 0 ? (
              <TableRow>
                <TableCell colSpan={8} align="center">
                  No transactions found
                </TableCell>
              </TableRow>
            ) : (
              transactions.map((transaction) => (
                <TableRow
                  key={transaction.transactionId}
                  sx={{ '&:last-child td, &:last-child th': { border: 0 } }}
                >
                  <TableCell>{transaction.transactionId}</TableCell>
                  <TableCell>{transaction.tradeId}</TableCell>
                  <TableCell>{transaction.version}</TableCell>
                  <TableCell>
                    <Typography variant="body2" fontWeight="bold">
                      {transaction.securityCode}
                    </Typography>
                  </TableCell>
                  <TableCell align="right">{transaction.quantity}</TableCell>
                  <TableCell>
                    <Chip 
                      label={transaction.action} 
                      color={getActionColor(transaction.action) as any}
                      size="small"
                    />
                  </TableCell>
                  <TableCell>
                    <Chip 
                      label={transaction.buySell} 
                      color={getBuySellColor(transaction.buySell) as any}
                      variant="outlined"
                      size="small"
                    />
                  </TableCell>
                  <TableCell>{formatDate(transaction.createdAt)}</TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </TableContainer>
    </Paper>
  );
};

export default TransactionTable;