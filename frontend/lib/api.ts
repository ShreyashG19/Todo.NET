import axios from "axios";

const API_BASE_URL = "http://localhost:5238";

// Create axios instance with default config
const apiClient = axios.create({
    baseURL: API_BASE_URL,
});

// Add request interceptor to include auth token
apiClient.interceptors.request.use(
    (config) => {
        const token = localStorage.getItem("authToken");
        if (token) {
            config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
    },
    (error) => {
        return Promise.reject(error);
    },
);

// Auth API
export const authApi = {
    login: (credentials: { username: string; password: string }) =>
        apiClient.post("/api/auth/login", credentials),

    register: (credentials: { username: string; password: string }) =>
        apiClient.post("/api/users/create", credentials),
};

// Todo API
export const todoApi = {
    getTodos: () => apiClient.get("/api/todos"),

    createTodo: (todo: { todoContent: string }) =>
        apiClient.post("/api/todos/create", todo),

    toggleTodo: (todoId: string) =>
        apiClient.patch(`/api/todos/toggle/${todoId}`),

    deleteTodo: (todoId: string) =>
        apiClient.delete(`/api/todos/delete/${todoId}`),
};
