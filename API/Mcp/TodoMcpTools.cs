using System.ComponentModel;
using System.Security.Claims;
using App.Core.Exceptions;
using App.Core.Interfaces;
using App.Core.Todos;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace App.API.Mcp;

[McpServerToolType]
public sealed class TodoMcpTools(ITodoService todoService, IUserContext userContext)
{
    private Guid CurrentUserId => Guid.Parse(userContext.UserId);

    [McpServerTool(
        Name = "list_todos",
        ReadOnly = true,
        Destructive = false,
        Idempotent = true,
        OpenWorld = false
    )]
    [Description("List all todo items belonging to the authenticated user.")]
    public Task<CallToolResult> ListTodosAsync(
        ClaimsPrincipal? user = null,
        CancellationToken cancellationToken = default
    )
    {
        return McpToolResultHelper.ExecuteAsync(
            user,
            async () => await todoService.GetTodoItemsAsync(CurrentUserId, cancellationToken)
        );
    }

    [McpServerTool(
        Name = "create_todo",
        ReadOnly = false,
        Destructive = false,
        Idempotent = false,
        OpenWorld = false
    )]
    [Description("Create a new todo item for the authenticated user.")]
    public Task<CallToolResult> CreateTodoAsync(
        [Description("Short title for the todo item (max 200 chars)")] string title,
        [Description("Optional description (max 1000 chars)")] string? description = null,
        ClaimsPrincipal? user = null,
        CancellationToken cancellationToken = default
    )
    {
        return McpToolResultHelper.ExecuteAsync(
            user,
            async () =>
            {
                if (string.IsNullOrWhiteSpace(title))
                {
                    throw new DomainValidationException(
                        "Todo title cannot be empty.",
                        "Invalid title"
                    );
                }

                return await todoService.CreateTodoItemAsync(
                    CurrentUserId,
                    new CreateTodoItemRequest(title.Trim(), description),
                    cancellationToken
                );
            }
        );
    }

    [McpServerTool(
        Name = "toggle_todo",
        ReadOnly = false,
        Destructive = false,
        Idempotent = false,
        OpenWorld = false
    )]
    [Description("Toggle or set the completion state of an existing todo item.")]
    public Task<CallToolResult> ToggleTodoAsync(
        [Description("Todo item unique ID (Guid)")] Guid id,
        [Description("Target completion state (omit to flip current state)")]
            bool? isCompleted = null,
        ClaimsPrincipal? user = null,
        CancellationToken cancellationToken = default
    )
    {
        return McpToolResultHelper.ExecuteAsync(
            user,
            async () =>
            {
                var existing =
                    await todoService.GetTodoItemByIdAsync(CurrentUserId, id, cancellationToken)
                    ?? throw new NotFoundException($"Todo item '{id}' was not found.");

                var updated = await todoService.UpdateTodoItemAsync(
                    CurrentUserId,
                    id,
                    new UpdateTodoItemRequest(
                        existing.Title,
                        existing.Description,
                        isCompleted ?? !existing.IsCompleted
                    ),
                    cancellationToken
                );
                return updated;
            }
        );
    }

    [McpServerTool(
        Name = "delete_todo",
        ReadOnly = false,
        Destructive = true,
        Idempotent = false,
        OpenWorld = false
    )]
    [Description("Delete an existing todo item by ID.")]
    public Task<CallToolResult> DeleteTodoAsync(
        [Description("Todo item unique ID (Guid)")] Guid id,
        ClaimsPrincipal? user = null,
        CancellationToken cancellationToken = default
    )
    {
        return McpToolResultHelper.ExecuteAsync(
            user,
            async () =>
            {
                var deleted = await todoService.DeleteTodoItemAsync(
                    CurrentUserId,
                    id,
                    cancellationToken
                );
                if (!deleted)
                {
                    throw new NotFoundException($"Todo item '{id}' was not found.");
                }

                return new { deleted = true, id };
            }
        );
    }
}
