import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import ProjectList from './components/ProjectList';
import './App.css';

function App() {
  return (
    <Router>
      <div className="app" dir="rtl">
        <nav className="navbar">
          <div className="navbar-container">
            <h1 className="navbar-brand">استودیو بابک</h1>
          </div>
        </nav>

        <main className="main-content">
          <Routes>
            <Route path="/" element={<ProjectList />} />
          </Routes>
        </main>

        <footer className="app-footer">
          <p>استودیو بابک © 2024</p>
        </footer>
      </div>
    </Router>
  );
}

export default App;
