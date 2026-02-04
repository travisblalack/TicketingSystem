const API_BASE = "http://localhost:5000/api"; // Adjust to your API port

const TicketApi = {
  search({ q, status, priority }) {
    const params = new URLSearchParams();
    if (q) params.set("q", q);
    if (status) params.set("status", status);
    if (priority) params.set("priority", priority);
    return Http.json(`${API_BASE}/tickets?${params.toString()}`);
  },
  get(id) {
    return Http.json(`${API_BASE}/tickets/${id}`);
  },
  create(dto) {
    return Http.json(`${API_BASE}/tickets`, { method: "POST", body: JSON.stringify(dto) });
  },
  update(id, dto) {
    return Http.json(`${API_BASE}/tickets/${id}`, { method: "PUT", body: JSON.stringify(dto) });
  },
  close(id, dto) {
    return Http.json(`${API_BASE}/tickets/${id}/close`, { method: "POST", body: JSON.stringify(dto) });
  },
  assign(id, dto) {
    return Http.json(`${API_BASE}/tickets/${id}/assign`, { method: "POST", body: JSON.stringify(dto) });
  }
};

const CommentApi = {
  list(ticketId) {
    return Http.json(`${API_BASE}/tickets/${ticketId}/comments`);
  },
  create(ticketId, dto) {
    return Http.json(`${API_BASE}/tickets/${ticketId}/comments`, { method: "POST", body: JSON.stringify(dto) });
  }
};
