const ticketBox = document.querySelector("#ticketBox");
const commentsBox = document.querySelector("#commentsBox");
const actions = document.querySelector("#actions");

const params = new URLSearchParams(location.search);
const ticketId = Number(params.get("id"));

if (!ticketId) {
  ticketBox.textContent = "Missing ticket id.";
  commentsBox.textContent = "";
} else {
  loadAll();
}

async function loadAll() {
  await Promise.all([loadTicket(), loadComments()]);
}

async function loadTicket() {
  ticketBox.textContent = "Loading...";
  try {
    const t = await TicketApi.get(ticketId);
    ticketBox.innerHTML = `
      <div><b>ID:</b> ${t.id}</div>
      <div><b>Title:</b> ${escapeHtml(t.title)}</div>
      <div><b>Status:</b> ${t.status}</div>
      <div><b>Priority:</b> ${t.priority}</div>
      <div><b>Description:</b><br/>${escapeHtml(t.description)}</div>
      <div><b>AssignedTo:</b> ${t.assignedTo ?? "(none)"}</div>
      <div><b>Updated:</b> ${new Date(t.updatedAt).toLocaleString()}</div>
    `;
  } catch (e) {
    ticketBox.textContent = `Error loading ticket: ${e.message}`;
  }
}

async function loadComments() {
  commentsBox.textContent = "Loading...";
  try {
    const comments = await CommentApi.list(ticketId);
    if (!comments.length) {
      commentsBox.innerHTML = "<div>No comments.</div>";
      return;
    }
    commentsBox.innerHTML = comments.map(c => `
      <div class="comment">
        <div><b>AuthorId:</b> ${c.authorId} | <b>At:</b> ${new Date(c.createdAt).toLocaleString()}</div>
        <div>${escapeHtml(c.body)}</div>
      </div>
    `).join("");
  } catch (e) {
    commentsBox.textContent = `Error loading comments: ${e.message}`;
  }
}

// Event delegation for action buttons
actions.addEventListener("click", async (ev) => {
  const btn = ev.target.closest("button[data-action]");
  if (!btn) return;

  const action = btn.dataset.action;

  try {
    if (action === "assign") {
      const assigneeId = Number(document.querySelector("#assigneeId").value);
      if (!assigneeId) throw new Error("Enter assigneeId.");
      await TicketApi.assign(ticketId, { assigneeId });
    }

    if (action === "close") {
      const reason = document.querySelector("#closeReason").value.trim();
      if (!reason) throw new Error("Enter close reason.");
      await TicketApi.close(ticketId, { reason });
    }

    await loadTicket();
  } catch (e) {
    alert(e.message);
  }
});

document.querySelector("#addCommentBtn").addEventListener("click", async () => {
  try {
    const body = document.querySelector("#commentBody").value.trim();
    if (!body) throw new Error("Comment body required.");
    await CommentApi.create(ticketId, { body });
    document.querySelector("#commentBody").value = "";
    await loadComments();
  } catch (e) {
    alert(e.message);
  }
});

function escapeHtml(s) {
  return String(s).replace(/[&<>"']/g, m => ({
    "&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#039;"
  }[m]));
}
