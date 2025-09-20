import React, { useState, useEffect } from 'react';
import {
  AppBar,
  Toolbar,
  Typography,
  Container,
  Box,
  Button,
  Fab,
  Alert,
  Snackbar,
} from '@mui/material';
import { Add as AddIcon, Refresh as RefreshIcon } from '@mui/icons-material';
import { ThemeProvider, createTheme } from '@mui/material/styles';
import CssBaseline from '@mui/material/CssBaseline';

import TransactionTable from './components/TransactionTable';
import PositionTable from './components/PositionTable';
import AddTransactionDialog from './components/AddTransactionDialog';
import { transactionApi, positionApi } from './services/api';
import { Transaction, Position, CreateTransaction } from './types';

const theme = createTheme({
  palette: {
    primary: {
      main: '#1976d2',
    },
    secondary: {
      main: '#dc004e',
    },
  },
});

function App() {
  const [transactions, setTransactions] = useState<Transaction[]>([]);
  const [positions, setPositions] = useState<Position[]>([]);
  const [loading, setLoading] = useState(false);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [snackbar, setSnackbar] = useState<{
    open: boolean;
    message: string;
    severity: 'success' | 'error';
  }>({
    open: false,
    message: '',
    severity: 'success',
  });

  const loadData = async () => {
    setLoading(true);
    try {
      const [transactionsData, positionsData] = await Promise.all([
        transactionApi.getAll(),
        positionApi.getAll(),
      ]);
      setTransactions(transactionsData);
      setPositions(positionsData);
    } catch (error) {
      showSnackbar('Failed to load data', 'error');
      console.error('Error loading data:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleAddTransaction = async (transaction: CreateTransaction) => {
    try {
      await transactionApi.create(transaction);
      showSnackbar('Transaction added successfully', 'success');
      await loadData(); // Reload all data
    } catch (error) {
      throw new Error('Failed to add transaction');
    }
  };

  const handleRecalculatePositions = async () => {
    try {
      setLoading(true);
      await positionApi.recalculate();
      showSnackbar('Positions recalculated successfully', 'success');
      await loadData();
    } catch (error) {
      showSnackbar('Failed to recalculate positions', 'error');
      console.error('Error recalculating positions:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleSeedExampleData = async () => {
    try {
      setLoading(true);
      const response = await positionApi.seedExampleData();
      showSnackbar(`Example data seeded: ${response.expectedResults}`, 'success');
      await loadData();
    } catch (error) {
      showSnackbar('Failed to seed example data', 'error');
      console.error('Error seeding example data:', error);
    } finally {
      setLoading(false);
    }
  };

  const showSnackbar = (message: string, severity: 'success' | 'error') => {
    setSnackbar({ open: true, message, severity });
  };

  const handleCloseSnackbar = () => {
    setSnackbar(prev => ({ ...prev, open: false }));
  };

  useEffect(() => {
    loadData();
  }, []);

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <AppBar position="static">
        <Toolbar>
          <Typography variant="h6" component="div" sx={{ flexGrow: 1 }}>
            Equity Position Management
          </Typography>
          <Button 
            color="inherit" 
            startIcon={<RefreshIcon />}
            onClick={loadData}
            disabled={loading}
          >
            Refresh
          </Button>
        </Toolbar>
      </AppBar>

      <Container maxWidth="xl" sx={{ mt: 4, mb: 4 }}>
        {/* Header Section */}
        <Box sx={{ mb: 4 }}>
          <Typography variant="h4" gutterBottom>
            Equity Position Management System
          </Typography>
          <Typography variant="body1" color="text.secondary">
            Manage equity transactions and view real-time position calculations
          </Typography>
        </Box>

        {/* Main Content */}
        <Box sx={{ 
          display: 'grid', 
          gridTemplateColumns: { xs: '1fr', md: '1fr 1fr' }, 
          gap: 3 
        }}>
          {/* Positions Section */}
          <Box>
            <Box sx={{ mb: 2, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
              <Typography variant="h5">Positions</Typography>
              <Button
                variant="outlined"
                size="small"
                onClick={handleRecalculatePositions}
                disabled={loading}
              >
                Recalculate
              </Button>
            </Box>
            <PositionTable positions={positions} loading={loading} />
          </Box>

          {/* Transactions Section */}
          <Box>
            <Typography variant="h5" sx={{ mb: 2 }}>
              Transactions
            </Typography>
            <TransactionTable transactions={transactions} loading={loading} />
          </Box>
        </Box>

        {/* Sample Data Information */}
        <Box sx={{ mt: 4, p: 3, backgroundColor: 'grey.100', borderRadius: 1 }}>
          <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 2 }}>
            <Typography variant="h6">
              Example Transactions (from requirements):
            </Typography>
            <Button
              variant="contained"
              color="secondary"
              onClick={handleSeedExampleData}
              disabled={loading}
              size="small"
            >
              Load Example Data
            </Button>
          </Box>
          <Box component="pre" sx={{ fontSize: '0.875rem', overflow: 'auto' }}>
{`| TransactionId | TradeId | Version | SecurityCode | Quantity | Action  | BuySell |
|---------------|---------|---------|--------------|----------|---------|---------|
| 1             | 1       | 1       | REL          | 50       | Insert  | Buy     |
| 2             | 2       | 1       | ITC          | 40       | Insert  | Sell    |
| 3             | 3       | 1       | INF          | 70       | Insert  | Buy     |
| 4             | 1       | 2       | REL          | 60       | Update  | Buy     |
| 5             | 2       | 2       | ITC          | 30       | Cancel  | Buy     |
| 6             | 4       | 1       | INF          | 20       | Insert  | Sell    |

Expected Output: REL: +60, ITC: 0, INF: +50`}
          </Box>
        </Box>
      </Container>

      {/* Floating Action Button */}
      <Fab
        color="primary"
        aria-label="add"
        sx={{ position: 'fixed', bottom: 16, right: 16 }}
        onClick={() => setDialogOpen(true)}
      >
        <AddIcon />
      </Fab>

      {/* Add Transaction Dialog */}
      <AddTransactionDialog
        open={dialogOpen}
        onClose={() => setDialogOpen(false)}
        onSubmit={handleAddTransaction}
      />

      {/* Snackbar for notifications */}
      <Snackbar
        open={snackbar.open}
        autoHideDuration={6000}
        onClose={handleCloseSnackbar}
      >
        <Alert
          onClose={handleCloseSnackbar}
          severity={snackbar.severity}
          sx={{ width: '100%' }}
        >
          {snackbar.message}
        </Alert>
      </Snackbar>
    </ThemeProvider>
  );
}

export default App;
