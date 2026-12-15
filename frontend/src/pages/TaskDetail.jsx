import { Link, useNavigate, useParams } from "react-router-dom";
import { useTasks } from "../context/TaskContext";
import StatusBadge from "../components/StatusBadge";
import PriorityBadge from "../components/PriorityBadge";

function TaskDetail() {
  const { id } = useParams();
  const { tasks, deleteTask } = useTasks();
  const navigate = useNavigate();

  const task = tasks.find((item) => item.id === Number(id));

  if (!task) {
    return (
      <div className="page-content">
        <h2>Task Not Found</h2>
        <Link to="/tasks">Back to Tasks</Link>
      </div>
    );
  }

  const handleDelete = () => {
    const confirmed = window.confirm(
      "Are you sure you want to delete this task?"
    );

    if (confirmed) {
      deleteTask(task.id);
      navigate("/tasks");
    }
  };

  return (
    <div className="page-content">
      <div className="page-heading">
        <div>
          <h1>Task Details</h1>
          <p>View information about this task.</p>
        </div>

        <Link to="/tasks" className="btn">
          Back to Tasks
        </Link>
      </div>

      <div className="card task-detail-card">
        <h2>{task.name}</h2>

        <div className="detail-row">
          <strong>Task ID:</strong>
          <span>{task.id}</span>
        </div>

        <div className="detail-row">
          <strong>Assigned User:</strong>
          <span>{task.userName || "Not assigned"}</span>
        </div>

        <div className="detail-row">
          <strong>Category:</strong>
          <span>{task.category || "Not specified"}</span>
        </div>

        <div className="detail-row">
          <strong>Priority:</strong>
          <PriorityBadge priority={task.priority} />
        </div>

        <div className="detail-row">
          <strong>Status:</strong>
          <StatusBadge status={task.status} />
        </div>

        <div className="detail-row">
          <strong>Due Date:</strong>
          <span>{task.dueDate}</span>
        </div>

        <div className="detail-actions">
          <Link
            to={`/tasks/${task.id}/edit`}
            className="btn btn-primary"
          >
            Edit Task
          </Link>

          <button
            className="delete-button"
            onClick={handleDelete}
          >
            Delete Task
          </button>
        </div>
      </div>
    </div>
  );
}

export default TaskDetail;