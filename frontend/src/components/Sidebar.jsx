import { NavLink } from "react-router-dom";

function Sidebar() {
  return (
    <aside className="sidebar">
      <div className="sidebar-brand">
        <h2>TaskFlow</h2>
        <p>Task Management</p>
      </div>

      <nav className="sidebar-nav">
        <NavLink to="/dashboard" className="sidebar-link">
          Dashboard
        </NavLink>

        <NavLink to="/tasks" className="sidebar-link">
          All Tasks
        </NavLink>

        <NavLink to="/tasks/new" className="sidebar-link">
          Create Task
        </NavLink>

        <NavLink to="/profile" className="sidebar-link">
          My Profile
        </NavLink>
      </nav>

      <div className="sidebar-footer">
        <p>Task Management System</p>
      </div>
    </aside>
  );
}

export default Sidebar;