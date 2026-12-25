export interface BranchRevenue {
  branchId: string;
  branchName: string;
  city: string;
  transactions: number;
  revenue: number;
}

export interface MedicineRevenue {
  medicineId: string;
  medicineName: string;
  category: string;
  unitsSold: number;
  revenue: number;
}

export interface SupplierSpending {
  supplierId: string;
  supplierName: string;
  city: string;
  totalOrders: number;
  totalSpend: number;
}

export interface DashboardData {
  branchRevenue: BranchRevenue[];
  medicineRevenue: MedicineRevenue[];
  supplierSpending: SupplierSpending[];
}