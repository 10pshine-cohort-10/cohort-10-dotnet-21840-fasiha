using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using TaskManagement.Api.Auth;

namespace TaskManagement.Api.Tasks;

public interface ITaskUpdatesClient
{
    Task TasksChanged();
}

[Authorize]
public sealed class TaskUpdatesHub : Hub<ITaskUpdatesClient>
{
    internal const string Administrators = "task-administrators";
    internal static string UserGroup(string id) => $"task-user:{id}";

    public override async Task OnConnectedAsync()
    {
        var group = Administrators;
        if (Context.User?.IsInRole(RoleNames.Admin) != true)
        {
            var userId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(userId))
            {
                Context.Abort();
                return;
            }

            group = UserGroup(userId);
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, group, Context.ConnectionAborted);
        await Clients.Caller.TasksChanged();
    }
}
