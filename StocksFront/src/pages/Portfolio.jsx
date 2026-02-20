import { useEffect, useState, useContext, useCallback } from "react";
import api from "../api/axios";
import { useNavigate } from "react-router-dom";
import { AuthContext } from "../context/AuthContext";

const Portfolio = () => {
  const [portfolios, setPortfolios] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [showCreateForm, setShowCreateForm] = useState(false);
  const [newPortfolioName, setNewPortfolioName] = useState("");
  const [creatingPortfolio, setCreatingPortfolio] = useState(false);
  const { logout } = useContext(AuthContext);
  const navigate = useNavigate();

  const fetchPortfolios = useCallback(async () => {
    try {
      setLoading(true);
      const res = await api.get("/Portfolio/summary");
      setPortfolios(res.data);
      setError("");
    } catch (err) {
      if (err.response?.status === 401) {
        logout();
        navigate("/login");
      } else {
        setError(err.response?.data?.message || "Failed to load portfolios");
      }
    } finally {
      setLoading(false);
    }
  }, [logout, navigate]);

  useEffect(() => {
    fetchPortfolios();
  }, [fetchPortfolios]);

  const handleCreatePortfolio = async () => {
    if (!newPortfolioName.trim()) {
      setError("Portfolio name is required");
      return;
    }
    
    try {
      setCreatingPortfolio(true);
      await api.post("/Portfolio/Create", { name: newPortfolioName });
      setNewPortfolioName("");
      setShowCreateForm(false);
      setError("");
      fetchPortfolios();
    } catch (err) {
      setError(err.response?.data?.message || "Failed to create portfolio");
    } finally {
      setCreatingPortfolio(false);
    }
  };

  const handleViewDetails = (portfolioName) => {
    navigate(`/portfolio/${portfolioName}`);
  };

  if (loading) return <div className="container"><p>Loading...</p></div>;

  return (
    <div className="container">
      <div className="portfolio-header">
        <h2>My Portfolios</h2>
        <button className="btn btn-primary" onClick={() => setShowCreateForm(!showCreateForm)}>
          Add Portfolio
        </button>
      </div>

      {showCreateForm && (
        <div className="create-portfolio-form" style={{ marginBottom: "20px", padding: "20px", border: "1px solid #ddd", borderRadius: "4px" }}>
          <input
            type="text"
            placeholder="Portfolio name"
            value={newPortfolioName}
            onChange={(e) => setNewPortfolioName(e.target.value)}
            style={{ padding: "8px", marginRight: "10px", width: "200px" }}
          />
          <button
            className="btn btn-primary"
            onClick={handleCreatePortfolio}
            disabled={creatingPortfolio}
            style={{ marginRight: "10px" }}
          >
            {creatingPortfolio ? "Creating..." : "Create"}
          </button>
          <button
            className="btn btn-secondary"
            onClick={() => {
              setShowCreateForm(false);
              setNewPortfolioName("");
            }}
          >
            Cancel
          </button>
        </div>
      )}
      
      {error && <div className="error-message">{error}</div>}
      
      {portfolios.length === 0 ? (
        <div className="empty-state">
          <p>No portfolios yet</p>
          <button className="btn btn-primary" onClick={() => setShowCreateForm(true)}>
            Create Your First Portfolio
          </button>
        </div>
      ) : (
        <div className="portfolios-grid">
          {portfolios.map((p) => (
            <div key={p.id} className="portfolio-card">
              <h3>{p.name}</h3>
              <p className="portfolio-id">ID: {p.id}</p>
              <button className="btn btn-secondary" onClick={() => handleViewDetails(p.name)}>
                View Details
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default Portfolio;