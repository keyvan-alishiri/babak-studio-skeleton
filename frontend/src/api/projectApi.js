import apiClient from './client';

export const projectApi = {
  // Get all projects
  getAll: async () => {
    return apiClient.get('/projects');
  },

  // Get project by ID
  getById: async (id) => {
    return apiClient.get(`/projects/${id}`);
  },

  // Create new project
  create: async (name, description) => {
    return apiClient.post('/projects', { name, description });
  },

  // Update project
  update: async (id, name, description) => {
    return apiClient.put(`/projects/${id}`, { name, description });
  },

  // Delete project
  delete: async (id) => {
    return apiClient.delete(`/projects/${id}`);
  },
};
