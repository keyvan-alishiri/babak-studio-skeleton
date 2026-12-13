import React, { useState, useEffect } from 'react';
import { projectApi } from '../api/projectApi';
import './ProjectList.css';

export default function ProjectList() {
  const [projects, setProjects] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const [formData, setFormData] = useState({ name: '', description: '' });

  // Fetch all projects
  const fetchProjects = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await projectApi.getAll();
      setProjects(data);
    } catch (err) {
      setError('خطا در دریافت پروژه‌ها');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  // Load projects on component mount
  useEffect(() => {
    fetchProjects();
  }, []);

  // Handle form submission
  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!formData.name.trim()) {
      setError('نام پروژه الزامی است');
      return;
    }

    try {
      setLoading(true);
      await projectApi.create(formData.name, formData.description);
      setFormData({ name: '', description: '' });
      await fetchProjects();
      setError(null);
    } catch (err) {
      setError('خطا در ایجاد پروژه');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  // Handle delete
  const handleDelete = async (id) => {
    if (!window.confirm('آیا مطمئن هستید؟')) return;

    try {
      setLoading(true);
      await projectApi.delete(id);
      await fetchProjects();
    } catch (err) {
      setError('خطا در حذف پروژه');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="project-list-container" dir="rtl">
      <h1>پروژه‌های من</h1>

      {error && <div className="error-message">{error}</div>}

      <form onSubmit={handleSubmit} className="project-form">
        <input
          type="text"
          placeholder="نام پروژه"
          value={formData.name}
          onChange={(e) => setFormData({ ...formData, name: e.target.value })}
          disabled={loading}
        />
        <textarea
          placeholder="توضیحات"
          value={formData.description}
          onChange={(e) => setFormData({ ...formData, description: e.target.value })}
          disabled={loading}
        />
        <button type="submit" disabled={loading}>
          {loading ? 'در حال ایجاد...' : 'افزودن پروژه'}
        </button>
      </form>

      <div className="projects-grid">
        {projects.length === 0 ? (
          <p>هیچ پروژه‌ای وجود ندارد</p>
        ) : (
          projects.map((project) => (
            <div key={project.id} className="project-card">
              <h3>{project.name}</h3>
              <p>{project.description}</p>
              <small>
                ایجاد شده: {new Date(project.createdAt).toLocaleDateString('fa-IR')}
              </small>
              <button
                onClick={() => handleDelete(project.id)}
                disabled={loading}
                className="delete-btn"
              >
                حذف
              </button>
            </div>
          ))
        )}
      </div>
    </div>
  );
}
