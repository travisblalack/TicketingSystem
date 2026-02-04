-- PostgreSQL schema for TicketTracker
-- Run this in pgAdmin 4 (or psql) against database: tickettracker

CREATE TABLE IF NOT EXISTS users (
  id SERIAL PRIMARY KEY,
  email TEXT NOT NULL UNIQUE,
  password_hash TEXT NOT NULL,
  role TEXT NOT NULL,
  created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS tickets (
  id SERIAL PRIMARY KEY,
  title TEXT NOT NULL,
  description TEXT NOT NULL,
  status TEXT NOT NULL,
  priority TEXT NOT NULL,
  created_by INT NOT NULL REFERENCES users(id),
  assigned_to INT NULL REFERENCES users(id),
  created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
  updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS comments (
  id SERIAL PRIMARY KEY,
  ticket_id INT NOT NULL REFERENCES tickets(id) ON DELETE CASCADE,
  author_id INT NOT NULL REFERENCES users(id),
  body TEXT NOT NULL,
  is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
  created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
  updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS ticket_audit (
  id SERIAL PRIMARY KEY,
  ticket_id INT NOT NULL REFERENCES tickets(id) ON DELETE CASCADE,
  actor_id INT NOT NULL REFERENCES users(id),
  action TEXT NOT NULL,
  old_value TEXT NULL,
  new_value TEXT NULL,
  created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Indexes
CREATE INDEX IF NOT EXISTS ix_tickets_status_priority ON tickets(status, priority);
CREATE INDEX IF NOT EXISTS ix_tickets_assigned_to ON tickets(assigned_to);
CREATE INDEX IF NOT EXISTS ix_comments_ticket_created ON comments(ticket_id, created_at);

-- Seed users (dev only)
INSERT INTO users(email, password_hash, role)
VALUES
('requester@local', 'devhash', 'Requester'),
('staff@local', 'devhash', 'Staff'),
('admin@local', 'devhash', 'Admin')
ON CONFLICT (email) DO NOTHING;
