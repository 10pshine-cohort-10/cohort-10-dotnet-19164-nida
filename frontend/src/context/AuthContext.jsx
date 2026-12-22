import { createContext, useContext, useEffect, useState } from "react";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => {
    const savedUser = localStorage.getItem("taskUser");
    return savedUser ? JSON.parse(savedUser) : null;
  });

  const [loading, setLoading] = useState(false);

  // Simulated login for frontend testing
  const login = async (email, password) => {
    setLoading(true);

    try {
      // Temporary demo validation.
      // Replace this with your backend login API later.
      if (!email || !password) {
        throw new Error("Please enter your email and password.");
      }

      const loggedInUser = {
        id: 1,
        name: email.split("@")[0],
        email: email,
        role: "User",
      };

      localStorage.setItem("taskUser", JSON.stringify(loggedInUser));
      setUser(loggedInUser);

      return { success: true };
    } catch (error) {
      return { success: false, message: error.message };
    } finally {
      setLoading(false);
    }
  };

  // Simulated signup for frontend testing
  const signup = async (name, email, password) => {
    setLoading(true);

    try {
      if (!name || !email || !password) {
        throw new Error("Please complete all fields.");
      }

      if (password.length < 6) {
        throw new Error("Password must contain at least 6 characters.");
      }

      const newUser = {
        id: Date.now(),
        name,
        email,
        role: "User",
      };

      localStorage.setItem("taskUser", JSON.stringify(newUser));
      setUser(newUser);

      return { success: true };
    } catch (error) {
      return { success: false, message: error.message };
    } finally {
      setLoading(false);
    }
  };

  const logout = () => {
    localStorage.removeItem("taskUser");
    setUser(null);
  };

  return (
    <AuthContext.Provider
      value={{ user, login, signup, logout, loading }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}