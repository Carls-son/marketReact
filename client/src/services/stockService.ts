export const fetchStockData = async (symbols: string) => {
  try {
    const response = await fetch(`/api/stocks/eod?symbols=${symbols}`);
    if (!response.ok) {
      throw new Error("Network response was not ok");
    }
    const data = await response.json();
    return data;
  } catch (error) {
    console.error("Error fetching stock data:", error);
    return null;
  }
};
