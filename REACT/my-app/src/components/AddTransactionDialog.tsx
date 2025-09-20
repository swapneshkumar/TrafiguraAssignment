import React, { useState } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Button,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  Alert,
  Box,
} from '@mui/material';
import { CreateTransaction } from '../types';

interface AddTransactionDialogProps {
  open: boolean;
  onClose: () => void;
  onSubmit: (transaction: CreateTransaction) => Promise<void>;
}

const AddTransactionDialog: React.FC<AddTransactionDialogProps> = ({
  open,
  onClose,
  onSubmit,
}) => {
  const [formData, setFormData] = useState<CreateTransaction>({
    tradeId: 0,
    version: 1,
    securityCode: '',
    quantity: 0,
    action: 'Insert',
    buySell: 'Buy',
  });
  const [error, setError] = useState<string>('');
  const [loading, setLoading] = useState(false);

  const handleChange = (field: keyof CreateTransaction) => (
    event: React.ChangeEvent<HTMLInputElement>
  ) => {
    setFormData(prev => ({
      ...prev,
      [field]: event.target.value,
    }));
  };

  const handleSubmit = async () => {
    setError('');
    setLoading(true);

    try {
      // Validation
      if (!formData.securityCode.trim()) {
        throw new Error('Security Code is required');
      }
      if (formData.quantity <= 0) {
        throw new Error('Quantity must be greater than 0');
      }
      if (formData.tradeId <= 0) {
        throw new Error('Trade ID must be greater than 0');
      }
      if (formData.version <= 0) {
        throw new Error('Version must be greater than 0');
      }

      await onSubmit(formData);
      handleClose();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'An error occurred');
    } finally {
      setLoading(false);
    }
  };

  const handleClose = () => {
    setFormData({
      tradeId: 0,
      version: 1,
      securityCode: '',
      quantity: 0,
      action: 'Insert',
      buySell: 'Buy',
    });
    setError('');
    onClose();
  };

  return (
    <Dialog open={open} onClose={handleClose} maxWidth="sm" fullWidth>
      <DialogTitle>Add New Transaction</DialogTitle>
      <DialogContent>
        {error && (
          <Alert severity="error" sx={{ mb: 2 }}>
            {error}
          </Alert>
        )}
        <Box sx={{ display: 'grid', gridTemplateColumns: 'repeat(2, 1fr)', gap: 2, mt: 1 }}>
          <TextField
            fullWidth
            label="Trade ID"
            type="number"
            value={formData.tradeId || ''}
            onChange={handleChange('tradeId')}
            required
          />
          <TextField
            fullWidth
            label="Version"
            type="number"
            value={formData.version || ''}
            onChange={handleChange('version')}
            required
          />
          <TextField
            fullWidth
            label="Security Code"
            value={formData.securityCode}
            onChange={handleChange('securityCode')}
            placeholder="e.g., REL, ITC, INF"
            required
          />
          <TextField
            fullWidth
            label="Quantity"
            type="number"
            value={formData.quantity || ''}
            onChange={handleChange('quantity')}
            required
          />
          <FormControl fullWidth>
            <InputLabel>Action</InputLabel>
            <Select
              value={formData.action}
              label="Action"
              onChange={(e) => setFormData(prev => ({ ...prev, action: e.target.value as any }))}
            >
              <MenuItem value="Insert">Insert</MenuItem>
              <MenuItem value="Update">Update</MenuItem>
              <MenuItem value="Cancel">Cancel</MenuItem>
            </Select>
          </FormControl>
          <FormControl fullWidth>
            <InputLabel>Buy/Sell</InputLabel>
            <Select
              value={formData.buySell}
              label="Buy/Sell"
              onChange={(e) => setFormData(prev => ({ ...prev, buySell: e.target.value as any }))}
            >
              <MenuItem value="Buy">Buy</MenuItem>
              <MenuItem value="Sell">Sell</MenuItem>
            </Select>
          </FormControl>
        </Box>
      </DialogContent>
      <DialogActions>
        <Button onClick={handleClose}>Cancel</Button>
        <Button 
          onClick={handleSubmit} 
          variant="contained" 
          disabled={loading}
        >
          {loading ? 'Adding...' : 'Add Transaction'}
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default AddTransactionDialog;