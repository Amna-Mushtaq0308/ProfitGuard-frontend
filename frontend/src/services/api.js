
const API_BASE_URL = "https://localhost:7021/api";

const api = {
    get: async (endpoint) => {
        const response = await fetch(`${API_BASE_URL}/${endpoint}`);

        if (!response.ok) {
            throw new Error("Failed to fetch data");
        }

        return response.json();
    },

    post: async (endpoint, data) => {
        const response = await fetch(`${API_BASE_URL}/${endpoint}`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(data)
        });

        if (!response.ok) {
            throw new Error("Failed to save data");
        }

        return response.json();
    }
};

export default api;
