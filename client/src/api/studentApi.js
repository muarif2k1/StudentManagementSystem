import apiClient from "./axios";

export const getStudents = async (params = {}) => {
  const response = await apiClient.get("/students", { params });
  return response.data.data; // PagedResult<StudentDto>
};

export const getStudentById = async (id) => {
  const response = await apiClient.get(`/students/${id}`);
  return response.data.data;
};

export const createStudent = async (student) => {
  const response = await apiClient.post("/students", student);
  return response.data.data;
};

export const updateStudent = async (id, student) => {
  const response = await apiClient.put(`/students/${id}`, student);
  return response.data.data;
};

export const deleteStudent = async (id) => {
  const response = await apiClient.delete(`/students/${id}`);
  return response.data;
};
