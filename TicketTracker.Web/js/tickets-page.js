const tbody = document.querySelector("#ticketsTable tbody");
document.querySelector("#searchBtn").addEventListener("click", loadTickets);

async function loadTickets() {
  tbody.innerHTML = "<tr><td colspan='6'>Loading...</td></tr>";
  try {
    const q = document.querySelector("#q").value.trim();
    const status = document.querySelector("#status").value;
    const priority = document.querySelector("#priority").value;

    const tickets = await TicketApi.search({ q, status, priority });
    tbody.innerHTML = tickets.map(renderTicketRow).join("") || "<tr><td colspan='6'>No results</td></tr>";
  } catch (e) {
    tbody.innerHTML = `<tr><td colspan='6'>Error: ${escapeHtml(e.message)}</td></tr>`;
  }
}

loadTickets();
