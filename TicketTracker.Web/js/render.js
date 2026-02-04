function renderTicketRow(t) {
  const updated = new Date(t.updatedAt).toLocaleString();
  return `
    <tr>
      <td>${t.id}</td>
      <td>${escapeHtml(t.title)}</td>
      <td>${t.status}</td>
      <td>${t.priority}</td>
      <td>${updated}</td>
      <td><a href="ticket.html?id=${t.id}">Open</a></td>
    </tr>`;
}

function escapeHtml(s) {
  return String(s).replace(/[&<>"']/g, m => ({
    "&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#039;"
  }[m]));
}
