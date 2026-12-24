"use client";

import { useEffect, useState } from "react";

import {
  Activity,
  Building2,
  Pill,
  Truck,
  Wallet,
  RefreshCw,
  Search,
} from "lucide-react";

import {
  BarChart,
  Bar,
  CartesianGrid,
  XAxis,
  YAxis,
  Tooltip,
  ResponsiveContainer,
} from "recharts";

import type { DashboardData } from "@/lib/types";

type ReportTab = "branches" | "medicines" | "suppliers";

const currency = new Intl.NumberFormat("en-GB", {
  style: "currency",
  currency: "GBP",
  maximumFractionDigits: 2,
});

function formatMoney(value: number) {
  return currency.format(value);
}

function formatNumber(value: number) {
  return value.toLocaleString("en-GB");
}

export default function Home() {
  const [data, setData] = useState<DashboardData | null>(
    null
  );

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [refresh, setRefresh] = useState(0);
  const [tab, setTab] = useState<ReportTab>("branches");
  const [search, setSearch] = useState("");

  useEffect(() => {
    const controller = new AbortController();

    async function loadData() {
      try {
        const response = await fetch("/api/reports", {
          cache: "no-store",
          signal: controller.signal,
        });

        if (!response.ok) {
          throw new Error("Unable to retrieve report data.");
        }

        const result: DashboardData = await response.json();

        setData(result);
        setError(null);
      } catch (err) {
        if (!controller.signal.aborted) {
          setError(
            err instanceof Error
              ? err.message
              : "An unexpected error occurred."
          );
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    void loadData();

    return () => controller.abort();
  }, [refresh]);

  function refreshData() {
    setLoading(true);
    setError(null);
    setRefresh((previous) => previous + 1);
  }

  if (loading) {
    return (
      <main className="flex min-h-screen items-center justify-center bg-slate-50 text-slate-900">
        <div className="text-center">
          <RefreshCw className="mx-auto mb-4 animate-spin text-teal-600" size={36} />
          <p>Loading PharmaFlow analytics...</p>
        </div>
      </main>
    );
  }

  if (error || !data) {
    return (
      <main className="flex min-h-screen items-center justify-center bg-slate-50 p-6 text-slate-900">
        <div className="rounded-xl border bg-white p-8 text-center shadow-sm">
          <h1 className="text-xl font-bold text-red-600">
            Unable to load dashboard
          </h1>
          <p className="mt-3 text-slate-600">
            {error ?? "No data available."}
          </p>
          <button
            onClick={refreshData}
            className="mt-5 rounded-lg bg-teal-700 px-5 py-3 text-white"
          >
            Try again
          </button>
        </div>
      </main>
    );
  }

  const totalRevenue = data.branchRevenue.reduce(
    (sum, branch) => sum + branch.revenue,
    0
  );

  const totalTransactions = data.branchRevenue.reduce(
    (sum, branch) => sum + branch.transactions,
    0
  );

  const totalSpend = data.supplierSpending.reduce(
    (sum, supplier) => sum + supplier.totalSpend,
    0
  );

  const normalizedSearch = search.trim().toLowerCase();

  const rows =
    tab === "branches"
      ? data.branchRevenue.map((item) => ({
          id: item.branchId,
          name: item.branchName,
          detail: item.city,
          quantity: item.transactions,
          amount: item.revenue,
        }))
      : tab === "medicines"
        ? data.medicineRevenue.map((item) => ({
            id: item.medicineId,
            name: item.medicineName,
            detail: item.category,
            quantity: item.unitsSold,
            amount: item.revenue,
          }))
        : data.supplierSpending.map((item) => ({
            id: item.supplierId,
            name: item.supplierName,
            detail: item.city,
            quantity: item.totalOrders,
            amount: item.totalSpend,
          }));

  const filteredRows = rows
    .filter((item) =>
      `${item.id} ${item.name} ${item.detail}`
        .toLowerCase()
        .includes(normalizedSearch)
    )
    .sort((a, b) => b.amount - a.amount);

  const chartData = filteredRows.slice(0, 10);

  const cards = [
    {
      title: "Retail Revenue",
      value: formatMoney(totalRevenue),
      icon: Wallet,
    },
    {
      title: "Retail Transactions",
      value: formatNumber(totalTransactions),
      icon: Activity,
    },
    {
      title: "Wholesale Spending",
      value: formatMoney(totalSpend),
      icon: Truck,
    },
    {
      title: "Pharmacy Branches",
      value: formatNumber(data.branchRevenue.length),
      icon: Building2,
    },
    {
      title: "Medicine Products",
      value: formatNumber(data.medicineRevenue.length),
      icon: Pill,
    },
    {
      title: "Suppliers",
      value: formatNumber(data.supplierSpending.length),
      icon: Truck,
    },
  ];

  const reportTitle =
    tab === "branches"
      ? "Branch Revenue"
      : tab === "medicines"
        ? "Medicine Revenue"
        : "Supplier Spending";

  const quantityLabel =
    tab === "branches"
      ? "Transactions"
      : tab === "medicines"
        ? "Units Sold"
        : "Orders";

  return (
    <main className="min-h-screen bg-slate-50 text-slate-900">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-7xl flex-wrap items-center justify-between gap-4 px-6 py-6">
          <div className="flex items-center gap-3">
            <div className="rounded-xl bg-teal-700 p-3 text-white">
              <Activity size={28} />
            </div>

            <div>
              <h1 className="text-2xl font-bold">
                PharmaFlow Analytics
              </h1>
              <p className="text-sm text-slate-500">
                Retail and wholesale pharmacy intelligence
              </p>
            </div>
          </div>

          <button
            onClick={refreshData}
            className="flex items-center gap-2 rounded-lg bg-teal-700 px-4 py-3 text-sm font-medium text-white hover:bg-teal-800"
          >
            <RefreshCw size={16} />
            Refresh Data
          </button>
        </div>
      </header>

      <div className="mx-auto max-w-7xl px-6 py-8">
        <div className="mb-6">
          <h2 className="text-2xl font-bold">
            Business Overview
          </h2>
          <p className="mt-1 text-sm text-slate-500">
            Analytics from the connected synthetic
            pharmacy dataset.
          </p>
        </div>

        <section className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {cards.map((card) => {
            const Icon = card.icon;

            return (
              <article
                key={card.title}
                className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm"
              >
                <div className="flex items-center justify-between">
                  <p className="text-sm font-medium text-slate-500">
                    {card.title}
                  </p>
                  <Icon size={22} className="text-teal-700" />
                </div>

                <p className="mt-4 text-2xl font-bold">
                  {card.value}
                </p>
              </article>
            );
          })}
        </section>

        <section className="mt-8 rounded-xl border border-slate-200 bg-white p-6 shadow-sm">
          <div className="mb-6 flex flex-wrap items-center gap-2">
            {(
              [
                ["branches", "Branches"],
                ["medicines", "Medicines"],
                ["suppliers", "Suppliers"],
              ] as const
            ).map(([value, label]) => (
              <button
                key={value}
                aria-pressed={tab === value}
                onClick={() => {
                  setTab(value);
                  setSearch("");
                }}
                className={`rounded-lg px-4 py-2 text-sm font-medium ${
                  tab === value
                    ? "bg-teal-700 text-white"
                    : "bg-slate-100 text-slate-700 hover:bg-slate-200"
                }`}
              >
                {label}
              </button>
            ))}
          </div>

          <div className="mb-6 flex flex-wrap items-center justify-between gap-4">
            <h2 className="text-xl font-semibold">
              {reportTitle}
            </h2>

            <div className="flex items-center gap-2 rounded-lg border border-slate-200 px-3 py-2">
              <Search size={18} className="text-slate-400" />
              <input
                aria-label="Search reports"
                value={search}
                onChange={(event) =>
                  setSearch(event.target.value)
                }
                placeholder="Search records..."
                className="bg-transparent text-sm text-slate-900 outline-none"
              />
            </div>
          </div>

          {filteredRows.length === 0 ? (
            <p className="py-12 text-center text-slate-500">
              No matching records.
            </p>
          ) : (
            <>
              <div className="h-96 min-w-0">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart
                    data={chartData}
                    layout="vertical"
                    margin={{
                      top: 5,
                      right: 20,
                      left: 10,
                      bottom: 5,
                    }}
                  >
                    <CartesianGrid
                      strokeDasharray="3 3"
                      horizontal={false}
                    />
                    <XAxis
                      type="number"
                      tickFormatter={(value) =>
                        `£${Math.round(value / 1000)}k`
                      }
                    />
                    <YAxis
                      type="category"
                      dataKey="id"
                      width={75}
                    />
                    <Tooltip
                      labelFormatter={(label) =>
                        chartData.find(
                          (item) => item.id === label
                        )?.name ?? String(label)
                      }
                      formatter={(value) =>
                        formatMoney(Number(value))
                      }
                    />
                    <Bar
                      dataKey="amount"
                      name={
                        tab === "suppliers"
                          ? "Spending"
                          : "Revenue"
                      }
                      fill="#0f766e"
                      radius={[0, 5, 5, 0]}
                    />
                  </BarChart>
                </ResponsiveContainer>
              </div>

              <div className="mt-8 overflow-x-auto">
                <table className="w-full text-left text-sm">
                  <thead className="bg-slate-100 text-slate-600">
                    <tr>
                      <th className="p-3">ID</th>
                      <th className="p-3">Name</th>
                      <th className="p-3">
                        {tab === "medicines"
                          ? "Category"
                          : "City"}
                      </th>
                      <th className="p-3 text-right">
                        {quantityLabel}
                      </th>
                      <th className="p-3 text-right">
                        {tab === "suppliers"
                          ? "Spending"
                          : "Revenue"}
                      </th>
                    </tr>
                  </thead>

                  <tbody>
                    {filteredRows.map((item) => (
                      <tr
                        key={item.id}
                        className="border-b border-slate-100 hover:bg-slate-50"
                      >
                        <td className="p-3 font-medium">
                          {item.id}
                        </td>
                        <td className="p-3">{item.name}</td>
                        <td className="p-3">{item.detail}</td>
                        <td className="p-3 text-right">
                          {formatNumber(item.quantity)}
                        </td>
                        <td className="p-3 text-right font-medium">
                          {formatMoney(item.amount)}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </>
          )}

          <p className="mt-4 text-sm text-slate-500">
            Showing {filteredRows.length} of {rows.length} records
          </p>
        </section>

        <footer className="mt-8 text-center text-sm text-slate-500">
          PharmaFlow Data Engineering Platform · Synthetic
          data for portfolio demonstration
        </footer>
      </div>
    </main>
  );
}