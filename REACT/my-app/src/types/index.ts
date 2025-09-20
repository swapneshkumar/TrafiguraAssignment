export interface Transaction {
  transactionId: number;
  tradeId: number;
  version: number;
  securityCode: string;
  quantity: number;
  action: 'Insert' | 'Update' | 'Cancel';
  buySell: 'Buy' | 'Sell';
  createdAt: string;
}

export interface CreateTransaction {
  tradeId: number;
  version: number;
  securityCode: string;
  quantity: number;
  action: 'Insert' | 'Update' | 'Cancel';
  buySell: 'Buy' | 'Sell';
}

export interface Position {
  id: number;
  securityCode: string;
  netQuantity: number;
  lastUpdated: string;
}