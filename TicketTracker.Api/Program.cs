using TicketTracker.Api.Application.Interfaces;
using TicketTracker.Api.Application.Policies;
using TicketTracker.Api.Application.Services;
using TicketTracker.Api.Infrastructure.Data;
using TicketTracker.Api.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Infrastructure
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<ITicketRepository, SqlTicketRepository>();
builder.Services.AddScoped<ICommentRepository, SqlCommentRepository>();
builder.Services.AddScoped<IAuditRepository, SqlAuditRepository>();

// Application
builder.Services.AddScoped<IAccessPolicy, StaffPolicy>();
builder.Services.AddScoped<TicketService>();

// CORS for static frontend
builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(p =>
        p.AllowAnyOrigin()
         .AllowAnyHeader()
         .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
