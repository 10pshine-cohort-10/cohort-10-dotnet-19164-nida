import { createContext, useContext, useEffect, useState } from "react";
import taskService from "../services/taskService";

const TaskContext = createContext();

export function TaskProvider({ children }) {
  const [tasks, setTasks] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  // Fetch tasks from the backend when the application loads
  useEffect(() => {
    let isMounted = true;

    async function fetchTasks() {
      try {
        const data = await taskService.getAll();

        if (isMounted) {
          setTasks(data);
          setError("");
        }
      } catch (err) {
        if (isMounted) {
          setError(err.message);
        }
      } finally {
        if (isMounted) {
          setLoading(false);
        }
      }
    }

    fetchTasks();

    return () => {
      isMounted = false;
    };
  }, []);

  // Create a task
  const addTask = async (task) => {
    const newTask = await taskService.create(task);

    setTasks((previousTasks) => [...previousTasks, newTask]);

    return newTask;
  };

  // Update a task
  const updateTask = async (id, updatedTask) => {
    await taskService.update(id, updatedTask);

    setTasks((previousTasks) =>
      previousTasks.map((task) =>
        task.id === Number(id)
          ? { ...task, ...updatedTask }
          : task
      )
    );
  };

  // Delete a task
  const deleteTask = async (id) => {
    await taskService.delete(id);

    setTasks((previousTasks) =>
      previousTasks.filter((task) => task.id !== Number(id))
    );
  };

  return (
    <TaskContext.Provider
      value={{
        tasks,
        loading,
        error,
        addTask,
        updateTask,
        deleteTask,
      }}
    >
      {children}
    </TaskContext.Provider>
  );
}

export function useTasks() {
  return useContext(TaskContext);
}