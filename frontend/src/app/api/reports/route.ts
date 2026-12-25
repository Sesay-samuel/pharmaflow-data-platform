import { connection, NextResponse } from "next/server";
import type { DashboardData } from "@/lib/types";

const DASHBOARD_QUERY = `
  query PharmaFlowDashboard {
    branchRevenue {
      branchId
      branchName
      city
      transactions
      revenue
    }

    medicineRevenue {
      medicineId
      medicineName
      category
      unitsSold
      revenue
    }

    supplierSpending {
      supplierId
      supplierName
      city
      totalOrders
      totalSpend
    }
  }
`;

interface GraphQLResponse {
  data?: DashboardData;
  errors?: { message: string }[];
}

export async function GET() {
  await connection();

  try {
    const endpoint =
      process.env.PHARMAFLOW_GRAPHQL_URL ??
      "http://127.0.0.1:5090/graphql";

    const response = await fetch(endpoint, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        query: DASHBOARD_QUERY,
      }),
      cache: "no-store",
      signal: AbortSignal.timeout(10000),
    });

    if (!response.ok) {
      throw new Error(
        `GraphQL request failed: ${response.status}`
      );
    }

    const result: GraphQLResponse =
      await response.json();

    if (result.errors?.length || !result.data) {
      throw new Error("GraphQL returned an error.");
    }

    return NextResponse.json(result.data);
  } catch (error) {
    console.error("PharmaFlow API error:", error);

    return NextResponse.json(
      {
        error: "Unable to retrieve PharmaFlow data.",
      },
      { status: 502 }
    );
  }
}