import axios from 'axios';
import { Transaction, CreateTransaction, Position } from '../types';

const API_BASE_URL = 'https://localhost:7029/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export const transactionApi = {
  getAll: (): Promise<Transaction[]> => 
    api.get<Transaction[]>('/transactions').then(response => response.data),
  
  getById: (id: number): Promise<Transaction> => 
    api.get<Transaction>(`/transactions/${id}`).then(response => response.data),
  
  getByTradeId: (tradeId: number): Promise<Transaction[]> => 
    api.get<Transaction[]>(`/transactions/trade/${tradeId}`).then(response => response.data),
  
  create: (transaction: CreateTransaction): Promise<Transaction> => 
    api.post<Transaction>('/transactions', transaction).then(response => response.data),
};

export const positionApi = {
  getAll: (): Promise<Position[]> => 
    api.get<Position[]>('/positions').then(response => response.data),
  
  getBySecurityCode: (securityCode: string): Promise<Position> => 
    api.get<Position>(`/positions/${securityCode}`).then(response => response.data),
  
  recalculate: (): Promise<void> => 
    api.post('/positions/recalculate').then(() => {}),
  
  seedExampleData: (): Promise<any> => 
    api.post('/positions/seed-example-data').then(response => response.data),
};