import React, { useEffect, useState } from "react";

const emptyForm = { name: "", email: "", age: "", course: "" };

export default function StudentForm({ initialData, onSubmit, onCancel, submitting }) {
  const [form, setForm] = useState(emptyForm);
  const [errors, setErrors] = useState({});

  useEffect(() => {
    if (initialData) {
      setForm({
        name: initialData.name ?? "",
        email: initialData.email ?? "",
        age: initialData.age ?? "",
        course: initialData.course ?? "",
      });
    } else {
      setForm(emptyForm);
    }
  }, [initialData]);

  const validate = () => {
    const next = {};
    if (!form.name.trim()) next.name = "Name is required.";
    if (!form.email.trim()) {
      next.email = "Email is required.";
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) {
      next.email = "Enter a valid email address.";
    }
    const ageNum = Number(form.age);
    if (!form.age || Number.isNaN(ageNum) || ageNum < 1 || ageNum > 120) {
      next.age = "Age must be between 1 and 120.";
    }
    if (!form.course.trim()) next.course = "Course is required.";
    setErrors(next);
    return Object.keys(next).length === 0;
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    if (!validate()) return;
    onSubmit({ ...form, age: Number(form.age) });
  };

  return (
    <form className="student-form" onSubmit={handleSubmit}>
      <h2>{initialData ? "Edit Student" : "Add Student"}</h2>

      <label htmlFor="name">Name</label>
      <input id="name" name="name" value={form.name} onChange={handleChange} />
      {errors.name && <span className="field-error">{errors.name}</span>}

      <label htmlFor="email">Email</label>
      <input id="email" name="email" type="email" value={form.email} onChange={handleChange} />
      {errors.email && <span className="field-error">{errors.email}</span>}

      <label htmlFor="age">Age</label>
      <input id="age" name="age" type="number" min="1" max="120" value={form.age} onChange={handleChange} />
      {errors.age && <span className="field-error">{errors.age}</span>}

      <label htmlFor="course">Course</label>
      <input id="course" name="course" value={form.course} onChange={handleChange} />
      {errors.course && <span className="field-error">{errors.course}</span>}

      <div className="form-actions">
        <button type="submit" disabled={submitting}>
          {submitting ? "Saving..." : initialData ? "Update" : "Create"}
        </button>
        <button type="button" className="secondary" onClick={onCancel}>
          Cancel
        </button>
      </div>
    </form>
  );
}
