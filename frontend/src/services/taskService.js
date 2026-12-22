import apiRequest from "./api";

const priorities = {
  Low: 0,
  Medium: 1,
  High: 2,
};

const statuses = {
  Pending: 0,
  NotStarted: 0,
  InProgress: 1,
  Completed: 2,
};

// Convert backend response into frontend format
function formatTask(task) {
  return {
    id: task.id,
    name: task.taskName,
    userName: task.userName,
    category: task.category,
    dueDate: task.dueDate,
    priority: Object.keys(priorities).find(
      (key) => priorities[key] === task.priority
    ),
    status: ["NotStarted", "InProgress", "Completed"][task.status],
  };
}

// Convert frontend task into backend request format
function formatTaskRequest(task) {
  return {
    ...(task.userName && { userName: task.userName }),
    taskName: task.name,
    dueDate: task.dueDate,
    category: task.category,
    priority: priorities[task.priority],
    status: statuses[task.status],
  };
}

const taskService = {
  async getAll() {
    const tasks = await apiRequest("/tasks");
    return tasks.map(formatTask);
  },

  async getById(id) {
    const task = await apiRequest(`/tasks/${id}`);
    return formatTask(task);
  },

  async create(task) {
  const result = await apiRequest("/tasks", {
    method: "POST",
    body: JSON.stringify(formatTaskRequest(task)),
  });

  return formatTask(result);
},


  update(id, task) {
    return apiRequest(`/tasks/${id}`, {
      method: "PUT",
      body: JSON.stringify(formatTaskRequest(task)),
    });
  },

  delete(id) {
    return apiRequest(`/tasks/${id}`, {
      method: "DELETE",
    });
  },
};

export default taskService;