import { useAuth } from "../context/AuthContext";
import { useNavigate } from "react-router-dom";

function UserProfile() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    const confirmed = window.confirm(
      "Are you sure you want to logout?"
    );

    if (confirmed) {
      logout();
      navigate("/login");
    }
  };

  return (
    <div className="page-content">
      <div className="page-heading">
        <div>
          <h1>My Profile</h1>
          <p>View your account information.</p>
        </div>
      </div>

      <div className="card profile-card">
        <div className="profile-avatar">
          {user?.name?.charAt(0).toUpperCase()}
        </div>

        <h2>{user?.name}</h2>
        <p className="profile-role">{user?.role}</p>

        <div className="profile-information">
          <div className="detail-row">
            <strong>Full Name</strong>
            <span>{user?.name}</span>
          </div>

          <div className="detail-row">
            <strong>Email Address</strong>
            <span>{user?.email}</span>
          </div>

          <div className="detail-row">
            <strong>Account Role</strong>
            <span>{user?.role}</span>
          </div>

          <div className="detail-row">
            <strong>Account ID</strong>
            <span>{user?.id}</span>
          </div>
        </div>

        <button
          className="btn btn-logout profile-logout"
          onClick={handleLogout}
        >
          Logout
        </button>
      </div>
    </div>
  );
}

export default UserProfile;