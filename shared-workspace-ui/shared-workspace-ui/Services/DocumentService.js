import api from "./api";

// GET: Get all documents
export const getAllDocuments = async () => {
  const response = await api.get("/api/documents");
  return response.data;
};

// GET: Get document by ID
export const getDocumentById = async (id) => {
  const response = await api.get(`/api/documents/${id}`);
  return response.data;
};

// POST: Create document
export const createDocument = async (documentData) => {
  const response = await api.post("/api/documents", documentData);
  return response.data;
};

// PUT: Update document
export const updateDocument = async (id, documentData) => {
  const response = await api.put(`/api/documents/${id}`, documentData);
  return response.data;
};

// DELETE: Delete document
export const deleteDocument = async (id) => {
  const response = await api.delete(`/api/documents/${id}`);
  return response.data;
};