using Dapper;
using TicketTracker.Api.Application.Interfaces;
using TicketTracker.Api.Domain;
using TicketTracker.Api.Infrastructure.Data;

namespace TicketTracker.Api.Infrastructure.Repositories;

public sealed class SqlCommentRepository : ICommentRepository
{
    private readonly DbConnectionFactory _factory;
    public SqlCommentRepository(DbConnectionFactory factory) => _factory = factory;

    public async Task<IReadOnlyList<Comment>> ListByTicketAsync(int ticketId)
    {
        const string sql = @"
SELECT
  id,
  ticket_id AS TicketId,
  author_id AS AuthorId,
  body,
  is_deleted AS IsDeleted,
  created_at AS CreatedAt,
  updated_at AS UpdatedAt
FROM comments
WHERE ticket_id = @TicketId AND is_deleted = FALSE
ORDER BY created_at ASC;";

        using var db = _factory.Create();
        var rows = await db.QueryAsync(sql, new { TicketId = ticketId });
        return rows.Select(MapComment).ToList();
    }

    public async Task<int> CreateAsync(Comment comment)
    {
        const string sql = @"
INSERT INTO comments(ticket_id, author_id, body, is_deleted, created_at, updated_at)
VALUES (@TicketId, @AuthorId, @Body, @IsDeleted, @CreatedAt, @UpdatedAt)
RETURNING id;";

        using var db = _factory.Create();
        return await db.ExecuteScalarAsync<int>(sql, new
        {
            comment.TicketId,
            comment.AuthorId,
            comment.Body,
            comment.IsDeleted,
            comment.CreatedAt,
            comment.UpdatedAt
        });
    }

    private static Comment MapComment(dynamic r)
        => new Comment(
            id: (int)r.id,
            ticketId: (int)r.ticketid,
            authorId: (int)r.authorid,
            body: (string)r.body,
            isDeleted: (bool)r.isdeleted,
            createdAt: (DateTime)r.createdat,
            updatedAt: (DateTime)r.updatedat
        );
}
