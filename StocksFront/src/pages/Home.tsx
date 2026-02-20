import { Link, useNavigate } from "react-router-dom";
import { useContext } from "react";
import { AuthContext } from "../context/AuthContext";

const Home = () => {
  const { token, logout } = useContext(AuthContext);
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate("/");
  };

  return (
    <div className="home-container">
      <nav className="navbar">
        <h1>📈 Stocks Portfolio</h1>
        <div className="nav-links">
          {token ? (
            <>
              <Link to="/portfolio">My Portfolio</Link>
              <button onClick={handleLogout} className="logout-btn">
                Logout
              </button>
            </>
          ) : (
            <>
              <Link to="/login">Login</Link>
              <Link to="/register">Register</Link>
            </>
          )}
        </div>
      </nav>
      
      <div className="hero">
        <h2>Welcome to Stocks Portfolio Manager</h2>
        <p>Manage your stock portfolio and track your investments</p>
        {!token && (
          <div className="cta-buttons">
            <Link to="/register" className="btn btn-primary">
              Get Started
            </Link>
            <Link to="/login" className="btn btn-secondary">
              Sign In
            </Link>
          </div>
        )}
      </div>
    </div>
  );
};

export default Home;