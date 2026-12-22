import { useState } from "react";
import { Link } from "react-router-dom";

import { useTasks } from "../context/TaskContext";
import StatusBadge from "../components/StatusBadge";
import PriorityBadge from "../components/PriorityBadge";

function TaskList() {
  const { tasks, deleteTask } = useTasks();

  const [searchTerm, setSearchTerm] = useState("");
  const [statusFilter, setStatusFilter] = useState("All");
  const [priorityFilter, setPriorityFilter] = useState("All");

  // Search and filter tasks
  const filteredTasks = tasks.filter((task) => {
    const matchesSearch = task.name
      .toLowerCase()
      .includes(searchTerm.toLowerCase());

    const matchesStatus =
      statusFilter === "All" || task.status === statusFilter;

    const matchesPriority =
      priorityFilter === "All" || task.priority === priorityFilter;

    return matchesSearch && matchesStatus && matchesPriority;
  });

  // Delete task after confirmation
  const handleDelete = (id) => {
    const confirmed = window.confirm(
      "Are you sure you want to delete this task?"
    );

    if (confirmed) {
      deleteTask(id);
    }
  };

  return (
    <div className="page-content">
      <div className="page-heading">
        <div>
          <h1>All Tasks</h1>
          <p>View, search and manage your tasks.</p>
        </div>

        <Link to="/tasks/new" className="btn btn-primary">
          + Create Task
        </Link>
      </div>

      {/* Search and filters */}
      <div className="task-filters">

        <input
          type="text"
          placeholder="Search tasks..."
          value={searchTerm}
          onChange={(event) => setSearchTerm(event.target.value)}
        />

        <select
          value={statusFilter}
          onChange={(event) => setStatusFilter(event.target.value)}
        >
          <option value="All">All Statuses</option>
          <option value="Pending">Pending</option>
          <option value="InProgress">In Progress</option>
          <option value="Completed">Completed</option>
        </select>

        <select
          value={priorityFilter}
          onChange={(event) => setPriorityFilter(event.target.value)}
        >
          <option value="All">All Priorities</option>
          <option value="Low">Low</option>
          <option value="Medium">Medium</option>
          <option value="High">High</option>
        </select>

      </div>

      {/* Task table */}
      <div className="card">
        <div className="card-heading">
          <h2>Tasks ({filteredTasks.length})</h2>
        </div>

        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>Task Name</th>
                <th>Category</th>
                <th>Priority</th>
                <th>Status</th>
                <th>Due Date</th>
                <th>Actions</th>
              </tr>
            </thead>

            <tbody>
              {filteredTasks.length > 0 ? (
                filteredTasks.map((task) => (
                  <tr key={task.id}>
                    <td>{task.name}</td>

                    <td>{task.category}</td>

                    <td>
                      <PriorityBadge priority={task.priority} />
                    </td>

                    <td>
                      <StatusBadge status={task.status} />
                    </td>

                    <td>{task.dueDate}</td>

                    <td className="task-actions">
                      <Link to={`/tasks/${task.id}`}>
                        View
                      </Link>

                      <Link to={`/tasks/${task.id}/edit`}>
                        Edit
                      </Link>

                      <button
                        className="delete-button"
                        onClick={() => handleDelete(task.id)}
                      >
                        Delete
                      </button>
                    </td>
                  </tr>
                ))
              ) : (
                <tr>
                  <td colSpan="6" className="empty-state">
                    No tasks found.
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}

export default TaskList;