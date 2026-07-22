import React, { useCallback, useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import {
  getStudents,
  createStudent,
  updateStudent,
  deleteStudent,
} from "../api/studentApi";
import StudentForm from "./StudentForm";

export default function StudentList() {
  const [students, setStudents] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize] = useState(10);
  const [searchTerm, setSearchTerm] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [editingStudent, setEditingStudent] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [submitting, setSubmitting] = useState(false);

  const { username, logout } = useAuth();
  const navigate = useNavigate();

  const fetchStudents = useCallback(async () => {
    setLoading(true);
    setError("");
    try {
      const result = await getStudents({
        pageNumber,
        pageSize,
        searchTerm: searchTerm || undefined,
      });
      setStudents(result.items);
      setTotalCount(result.totalCount);
    } catch (err) {
      setError(err.response?.data?.message || "Failed to load students.");
    } finally {
      setLoading(false);
    }
  }, [pageNumber, pageSize, searchTerm]);

  useEffect(() => {
    fetchStudents();
  }, [fetchStudents]);

  const handleLogout = () => {
    logout();
    navigate("/login");
  };

  const handleCreateOrUpdate = async (formData) => {
    setSubmitting(true);
    setError("");
    try {
      if (editingStudent) {
        await updateStudent(editingStudent.id, formData);
      } else {
        await createStudent(formData);
      }
      setShowForm(false);
      setEditingStudent(null);
      await fetchStudents();
    } catch (err) {
      setError(err.response?.data?.message || "Failed to save student.");
    } finally {
      setSubmitting(false);
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm("Are you sure you want to delete this student?")) return;
    try {
      await deleteStudent(id);
      await fetchStudents();
    } catch (err) {
      setError(err.response?.data?.message || "Failed to delete student.");
    }
  };

  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));

  return (
    <div className="page">
      <header className="page-header">
        <h1>Students</h1>
        <div className="header-actions">
          <span>Signed in as {username}</span>
          <button onClick={handleLogout} className="secondary">
            Logout
          </button>
        </div>
      </header>

      {error && <div className="alert alert-error">{error}</div>}

      <div className="toolbar">
        <input
          type="text"
          placeholder="Search by name, email or course..."
          value={searchTerm}
          onChange={(e) => {
            setSearchTerm(e.target.value);
            setPageNumber(1);
          }}
        />
        <button
          onClick={() => {
            setEditingStudent(null);
            setShowForm(true);
          }}
        >
          + Add Student
        </button>
      </div>

      {showForm && (
        <div className="modal-overlay">
          <div className="modal">
            <StudentForm
              initialData={editingStudent}
              submitting={submitting}
              onSubmit={handleCreateOrUpdate}
              onCancel={() => {
                setShowForm(false);
                setEditingStudent(null);
              }}
            />
          </div>
        </div>
      )}

      {loading ? (
        <p>Loading students...</p>
      ) : (
        <>
          <table className="student-table">
            <thead>
              <tr>
                <th>Name</th>
                <th>Email</th>
                <th>Age</th>
                <th>Course</th>
                <th>Created</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {students.length === 0 ? (
                <tr>
                  <td colSpan="6" className="empty-row">
                    No students found.
                  </td>
                </tr>
              ) : (
                students.map((s) => (
                  <tr key={s.id}>
                    <td>{s.name}</td>
                    <td>{s.email}</td>
                    <td>{s.age}</td>
                    <td>{s.course}</td>
                    <td>{new Date(s.createdDate).toLocaleDateString()}</td>
                    <td className="actions-cell">
                      <button
                        className="link-button"
                        onClick={() => {
                          setEditingStudent(s);
                          setShowForm(true);
                        }}
                      >
                        Edit
                      </button>
                      <button className="link-button danger" onClick={() => handleDelete(s.id)}>
                        Delete
                      </button>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>

          <div className="pagination">
            <button
              disabled={pageNumber <= 1}
              onClick={() => setPageNumber((p) => Math.max(1, p - 1))}
            >
              Previous
            </button>
            <span>
              Page {pageNumber} of {totalPages} ({totalCount} students)
            </span>
            <button
              disabled={pageNumber >= totalPages}
              onClick={() => setPageNumber((p) => Math.min(totalPages, p + 1))}
            >
              Next
            </button>
          </div>
        </>
      )}
    </div>
  );
}
