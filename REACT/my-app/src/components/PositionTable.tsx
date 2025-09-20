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
  Box,
} from '@mui/material';
import { Position } from '../types';

interface PositionTableProps {
  positions: Position[];
  loading?: boolean;
}

const PositionTable: React.FC<PositionTableProps> = ({ 
  positions, 
  loading = false 
}) => {
  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleString();
  };

  const getQuantityColor = (quantity: number) => {
    if (quantity > 0) return 'success';
    if (quantity < 0) return 'error';
    return 'default';
  };

  const formatQuantity = (quantity: number) => {
    const sign = quantity >= 0 ? '+' : '';
    return `${sign}${quantity}`;
  };

  if (loading) {
    return (
      <Paper sx={{ p: 2 }}>
        <Typography>Loading positions...</Typography>
      </Paper>
    );
  }

  return (
    <Paper sx={{ width: '100%', overflow: 'hidden' }}>
      <Typography variant="h6" sx={{ p: 2 }}>
        Current Positions
      </Typography>
      <TableContainer>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>Security Code</TableCell>
              <TableCell align="right">Net Quantity</TableCell>
              <TableCell>Last Updated</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {positions.length === 0 ? (
              <TableRow>
                <TableCell colSpan={3} align="center">
                  No positions found
                </TableCell>
              </TableRow>
            ) : (
              positions.map((position) => (
                <TableRow
                  key={position.id}
                  sx={{ '&:last-child td, &:last-child th': { border: 0 } }}
                >
                  <TableCell>
                    <Typography variant="body1" fontWeight="bold">
                      {position.securityCode}
                    </Typography>
                  </TableCell>
                  <TableCell align="right">
                    <Box display="flex" justifyContent="flex-end">
                      <Chip 
                        label={formatQuantity(position.netQuantity)}
                        color={getQuantityColor(position.netQuantity) as any}
                        size="small"
                        sx={{ minWidth: 70 }}
                      />
                    </Box>
                  </TableCell>
                  <TableCell>{formatDate(position.lastUpdated)}</TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </TableContainer>
      
      {/* Summary Section */}
      {positions.length > 0 && (
        <Box sx={{ p: 2, backgroundColor: 'grey.50' }}>
          <Typography variant="subtitle2" color="text.secondary">
            Example Output Format:
          </Typography>
          <Box sx={{ mt: 1, fontFamily: 'monospace', fontSize: '0.875rem' }}>
            {positions.map(position => (
              <div key={position.securityCode}>
                {position.securityCode}: {formatQuantity(position.netQuantity)}
              </div>
            ))}
          </Box>
        </Box>
      )}
    </Paper>
  );
};

export default PositionTable;