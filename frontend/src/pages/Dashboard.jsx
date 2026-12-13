import { useAuth } from "../context/AuthContext";
import StatusBadge from "../components/StatusBadge";
import PriorityBadge from "../components/PriorityBadge";
import { Link } from "react-router-dom";

function Dashboard() {
  const { user } = useAuth();

  // Temporary sample data
  const tasks = [
    {
      id: 1,
      name: "Complete project documentation",
      priority: "High",
      status: "InProgress",
      dueDate: "2026-12-15",
    },
    {
      id: 2,
      name: "Review database design",
      priority: "Medium",
      status: "Pending",
      dueDate: "2026-12-18",
    },
    {
      id: 3,
      name: "Prepare project presentation",
      priority: "Low",
      status: "Completed",
      dueDate: "2026-12-10",
    },
    {
      id: 4,
      name: "Test API endpoints",
      priority: "High",
      status: "Pending",
      dueDate: "2026-12-20",
    },
  ];

  const completedTasks = tasks.filter(
    (task) => task.status === "Completed"
  ).length;

  const pendingTasks = tasks.filter(
    (task) => task.status === "Pending"
  ).length;

  const inProgressTasks = tasks.filter(
    (task) => task.status === "InProgress"
  ).length;

  const totalTasks = tasks.length;

  return (
    <div className="page-content">
      <div className="page-heading">
        <div>
          <h1>Dashboard</h1>
          <p>Welcome back, {user?.name}! Here's your task overview.</p>
        </div>

        <Link to="/tasks/new" className="btn btn-primary">
          + Create Task
        </Link>
      </div>

      {/* Statistics */}
      <div className="stats-grid">

        <div className="stat-card">
          <h3>Total Tasks</h3>
          <p className="stat-number">{totalTasks}</p>
        </div>

        <div className="stat-card">
          <h3>Completed</h3>
          <p className="stat-number">{completedTasks}</p>
        </div>

        <div className="stat-card">
          <h3>In Progress</h3>
          <p className="stat-number">{inProgressTasks}</p>
        </div>

        <div className="stat-card">
          <h3>Pending</h3>
          <p className="stat-number">{pendingTasks}</p>
        </div>

      </div>

      {/* Recent Tasks */}
      <div className="card">
        <div className="card-heading">
          <h2>Recent Tasks</h2>

          <Link to="/tasks">
            View All
          </Link>
        </div>

        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>Task Name</th>
                <th>Priority</th>
                <th>Status</th>
                <th>Due Date</th>
                <th>Action</th>
              </tr>
            </thead>

            <tbody>
              {tasks.map((task) => (
                <tr key={task.id}>
                  <td>{task.name}</td>

                  <td>
                    <PriorityBadge priority={task.priority} />
                  </td>

                  <td>
                    <StatusBadge status={task.status} />
                  </td>

                  <td>{task.dueDate}</td>

                  <td>
                    <Link to={`/tasks/${task.id}`}>
                      View
                    </Link>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}

export default Dashboard;