import { useEffect, useState, useContext } from "react";
import { useParams, useNavigate } from "react-router-dom";
import api from "../api/axios";
import { AuthContext } from "../context/AuthContext";

const PortfolioDetails = () => {
  const { portfolioName } = useParams();
  const [details, setDetails] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [showAddStockForm, setShowAddStockForm] = useState(false);
  const [symbolInput, setSymbolInput] = useState("");
  const [symbols, setSymbols] = useState([]);
  const [addingStock, setAddingStock] = useState(false);
  const { logout } = useContext(AuthContext);
  const navigate = useNavigate();

  useEffect(() => {
    fetchPortfolioDetails();
  }, [portfolioName]);

  const fetchPortfolioDetails = async () => {
    try {
      setLoading(true);
      const res = await api.get(`/Portfolio/${portfolioName}/details`);
      setDetails(res.data);
      setError("");
    } catch (err) {
      if (err.response?.status === 401) {
        logout();
        navigate("/login");
      } else {
        setError(err.response?.data?.message || "Failed to load portfolio details");
      }
    } finally {
      setLoading(false);
    }
  };

  const handleAddSymbol = () => {
    const upperSymbol = symbolInput.trim().toUpperCase();
    if (!upperSymbol) {
      setError("Please enter a symbol");
      return;
    }
    if (symbols.includes(upperSymbol)) {
      setError("Symbol already added");
      return;
    }
    setSymbols([...symbols, upperSymbol]);
    setSymbolInput("");
    setError("");
  };

  const handleRemoveSymbol = (index) => {
    setSymbols(symbols.filter((_, i) => i !== index));
  };

  const handleAddStocks = async () => {
    if (symbols.length === 0) {
      setError("Please add at least one stock symbol");
      return;
    }

    try {
      setAddingStock(true);
      await api.post(`/Portfolio/AddStock?portfolioName=${encodeURIComponent(portfolioName)}`, {
        symbols,
      });
      setSymbols([]);
      setSymbolInput("");
      setShowAddStockForm(false);
      setError("");
      fetchPortfolioDetails();
    } catch (err) {
      setError(err.response?.data?.message || "Failed to add stocks");
    } finally {
      setAddingStock(false);
    }
  };

  const handleKeyPress = (e) => {
    if (e.key === "Enter") {
      e.preventDefault();
      handleAddSymbol();
    }
  };

  if (loading) return <div className="container"><p>Loading...</p></div>;

  return (
    <div className="container">
      <div className="portfolio-header">
        <button className="btn btn-secondary" onClick={() => navigate("/portfolio")}>
          ← Back
        </button>
        <h2>Portfolio: {portfolioName}</h2>
        <button className="btn btn-primary" onClick={() => setShowAddStockForm(!showAddStockForm)}>
          Add Stocks
        </button>
      </div>

      {showAddStockForm && (
        <div className="add-stock-form" style={{ marginBottom: "20px", padding: "20px", border: "1px solid #ddd", borderRadius: "4px" }}>
          <div style={{ marginBottom: "15px" }}>
            <input
              type="text"
              placeholder="Enter stock symbol (e.g., AAPL)"
              value={symbolInput}
              onChange={(e) => setSymbolInput(e.target.value.toUpperCase())}
              onKeyPress={handleKeyPress}
              style={{ padding: "8px", marginRight: "10px", width: "150px" }}
            />
            <button
              className="btn btn-primary"
              onClick={handleAddSymbol}
              style={{ marginRight: "10px" }}
            >
              Add Symbol
            </button>
          </div>

          {symbols.length > 0 && (
            <div style={{ marginBottom: "15px", padding: "10px", backgroundColor: "#f9f9f9", borderRadius: "4px" }}>
              <strong>Selected Symbols ({symbols.length}):</strong>
              <div style={{ marginTop: "10px", display: "flex", flexWrap: "wrap", gap: "8px" }}>
                {symbols.map((symbol, index) => (
                  <div
                    key={index}
                    style={{
                      display: "flex",
                      alignItems: "center",
                      padding: "6px 12px",
                      backgroundColor: "#e3f2fd",
                      borderRadius: "20px",
                      border: "1px solid #90caf9",
                    }}
                  >
                    <span style={{ marginRight: "8px" }}>{symbol}</span>
                    <button
                      className="btn btn-secondary"
                      onClick={() => handleRemoveSymbol(index)}
                      style={{
                        padding: "2px 6px",
                        fontSize: "12px",
                        background: "none",
                        border: "none",
                        color: "#d32f2f",
                        cursor: "pointer",
                        fontWeight: "bold",
                      }}
                    >
                      ×
                    </button>
                  </div>
                ))}
              </div>
            </div>
          )}

          <div>
            <button
              className="btn btn-primary"
              onClick={handleAddStocks}
              disabled={addingStock || symbols.length === 0}
              style={{ marginRight: "10px" }}
            >
              {addingStock ? "Adding..." : `Add ${symbols.length} Stock${symbols.length !== 1 ? "s" : ""}`}
            </button>
            <button
              className="btn btn-secondary"
              onClick={() => {
                setShowAddStockForm(false);
                setSymbolInput("");
                setSymbols([]);
                setError("");
              }}
            >
              Cancel
            </button>
          </div>
        </div>
      )}

      {error && <div className="error-message">{error}</div>}

      {details ? (
        <div className="portfolio-details">
          <div className="summary" style={{ padding: "20px", backgroundColor: "#f5f5f5", borderRadius: "4px", marginBottom: "20px" }}>
            <h3>Summary</h3>
            {details.stocks && details.stocks.length > 0 ? (
              <>
                <p><strong>Total Invested:</strong> ${details.stocks.reduce((sum, stock) => sum + stock.purchasePrice, 0).toFixed(2)}</p>
                <p><strong>Current Value:</strong> ${details.stocks.reduce((sum, stock) => sum + stock.realTimePrice, 0).toFixed(2)}</p>
                <p><strong>Total Gain/Loss:</strong> ${details.stocks.reduce((sum, stock) => sum + stock.profitLoss, 0).toFixed(2)}</p>
              </>
            ) : (
              <>
                <p><strong>Total Invested:</strong> $0.00</p>
                <p><strong>Current Value:</strong> $0.00</p>
                <p><strong>Total Gain/Loss:</strong> $0.00</p>
              </>
            )}
          </div>

          <h3>Holdings</h3>
          {details.stocks && details.stocks.length > 0 ? (
            <div className="stocks-table">
              <table style={{ width: "100%", borderCollapse: "collapse" }}>
                <thead>
                  <tr style={{ borderBottom: "2px solid #ddd" }}>
                    <th style={{ padding: "10px", textAlign: "left" }}>Symbol</th>
                    <th style={{ padding: "10px", textAlign: "right" }}>Purchase Price</th>
                    <th style={{ padding: "10px", textAlign: "right" }}>Real Time Price</th>
                    <th style={{ padding: "10px", textAlign: "right" }}>Profit/Loss</th>
                  </tr>
                </thead>
                <tbody>
                  {details.stocks.map((stock, index) => (
                    <tr key={index} style={{ borderBottom: "1px solid #eee" }}>
                      <td style={{ padding: "10px" }}>{stock.symbol}</td>
                      <td style={{ padding: "10px", textAlign: "right" }}>${stock.purchasePrice?.toFixed(2) || "0.00"}</td>
                      <td style={{ padding: "10px", textAlign: "right" }}>${stock.realTimePrice?.toFixed(2) || "0.00"}</td>
                      <td style={{ padding: "10px", textAlign: "right", color: stock.profitLoss >= 0 ? "#2e7d32" : "#d32f2f" }}>
                        ${stock.profitLoss?.toFixed(2) || "0.00"}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          ) : (
            <p>No stocks in this portfolio yet</p>
          )}
        </div>
      ) : (
        <p>Portfolio not found</p>
      )}
    </div>
  );
};

export default PortfolioDetails;
