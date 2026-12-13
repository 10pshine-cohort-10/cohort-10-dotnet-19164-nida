import { useState } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";

import { useTasks } from "../context/TaskContext";
import { useAuth } from "../context/AuthContext";

function NewTask() {
  const { id } = useParams();
  const isEditing = Boolean(id);

  const { tasks, loading, addTask, updateTask } = useTasks();
  const { user } = useAuth();

  const navigate = useNavigate();

  const existingTask = isEditing
    ? tasks.find((task) => task.id === Number(id))
    : null;

  const [formData, setFormData] = useState({
    name: existingTask?.name || "",
    userName: existingTask?.userName || user?.name || "",
    category: existingTask?.category || "",
    priority: existingTask?.priority || "Medium",
    status: existingTask?.status || "Pending",
    dueDate: existingTask?.dueDate || "",
  });

  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);

  const today = new Date();

const localToday = [
  today.getFullYear(),
  String(today.getMonth() + 1).padStart(2, "0"),
  String(today.getDate()).padStart(2, "0"),
].join("-");
  if (isEditing && loading) {
    return <div className="page-content">Loading task...</div>;
  }

  if (isEditing && !existingTask) {
    return (
      <div className="page-content">
        <h2>Task Not Found</h2>
        <Link to="/tasks">Back to Tasks</Link>
      </div>
    );
  }

  const handleChange = (event) => {
    const { name, value } = event.target;

    setFormData((previousData) => ({
      ...previousData,
      [name]: value,
    }));
  };

  const handleSubmit = async (event) => {
    event.preventDefault();
    setError("");



    if (formData.dueDate < localToday) {
      setError("Due date cannot be in the past.");
      return;
    }

    setSaving(true);

    try {
      if (isEditing) {
        await updateTask(id, formData);
      } else {
        await addTask(formData);
      }

      navigate("/tasks");
    } catch (err) {
      setError(err.message || "Something went wrong. Please try again.");
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="page-content">
      <div className="page-heading">
        <div>
          <h1>{isEditing ? "Edit Task" : "Create New Task"}</h1>
          <p>
            {isEditing
              ? "Update the task information."
              : "Enter the details for your new task."}
          </p>
        </div>
      </div>

      <div className="card form-container">
        {error && <div className="error-message">{error}</div>}

        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label htmlFor="name">Task Name</label>

            <input
              id="name"
              name="name"
              type="text"
              value={formData.name}
              onChange={handleChange}
              placeholder="Enter task name"
              maxLength={300}
              required
            />
          </div>

          <div className="form-group">
            <label htmlFor="userName">Assigned User</label>

            <input
              id="userName"
              name="userName"
              type="text"
              value={formData.userName}
              onChange={handleChange}
              placeholder="Enter assigned username"
              required
            />
          </div>

          <div className="form-group">
            <label htmlFor="category">Category</label>

            <select
              id="category"
              name="category"
              value={formData.category}
              onChange={handleChange}
              required
            >
              <option value="">Select Category</option>
              <option value="Work">Work</option>
              <option value="Personal">Personal</option>
              <option value="Education">Education</option>
              <option value="Health">Health</option>
              <option value="Other">Other</option>
            </select>
          </div>

          <div className="form-row">
            <div className="form-group">
              <label htmlFor="priority">Priority</label>

              <select
                id="priority"
                name="priority"
                value={formData.priority}
                onChange={handleChange}
              >
                <option value="Low">Low</option>
                <option value="Medium">Medium</option>
                <option value="High">High</option>
              </select>
            </div>

            <div className="form-group">
              <label htmlFor="status">Status</label>

              <select
                id="status"
                name="status"
                value={formData.status}
                onChange={handleChange}
              >
                <option value="Pending">Not Started</option>
                <option value="InProgress">In Progress</option>
                <option value="Completed">Completed</option>
              </select>
            </div>
          </div>

          <div className="form-group">
            <label htmlFor="dueDate">Due Date</label>

            <input
              id="dueDate"
              name="dueDate"
              type="date"
              value={formData.dueDate}
              onChange={handleChange}
              min={localToday}
              required
            />
          </div>

          <div className="form-actions">
            <Link to="/tasks" className="btn">
              Cancel
            </Link>

            <button
              type="submit"
              className="btn btn-primary"
              disabled={saving}
            >
              {saving
                ? "Saving..."
                : isEditing
                  ? "Save Changes"
                  : "Create Task"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

export default NewTask;