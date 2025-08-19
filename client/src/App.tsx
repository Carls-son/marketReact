import React, { useState } from "react";
import { fetchStockData } from "./services/stockService";

interface StockData {
  symbol: string;
  open: number;
  close: number;
  date: string;
}

const App: React.FC = () => {
  const [stocks, setStocks] = useState<StockData[]>([]);
  const [loading, setLoading] = useState(false);
  const [fetched, setFetched] = useState(false);

  const loadData = async () => {
    setLoading(true);
    setFetched(true);
    const data = await fetchStockData("AAPL,MSFT,GOOG");
    console.log("Fetched data:", data);
    if (data?.data) {
      setStocks(data.data);
    } else {
      setStocks([]);
    }
    setLoading(false);
  };

  if (loading) return <p>Loading...</p>;
  if (fetched && !stocks.length && !loading) return <p>No data found.</p>;

  return (
    <div>
      <h1>Stock Prices</h1>
      <button onClick={loadData}>Fetch Data</button>
      {stocks.length > 0 && (
        <table>
          <thead>
            <tr>
              <th>Symbol</th>
              <th>Date</th>
              <th>Open</th>
              <th>Close</th>
            </tr>
          </thead>
          <tbody>
            {stocks.map((stock) => (
              <tr key={stock.symbol + stock.date}>
                <td>{stock.symbol}</td>
                <td>{stock.date}</td>
                <td>{stock.open}</td>
                <td>{stock.close}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
};

export default App;
