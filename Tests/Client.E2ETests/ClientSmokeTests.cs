using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace App.Client.E2ETests;

[TestClass]
public sealed class ClientSmokeTests : E2ETestBase
{
    [TestMethod]
    [Timeout(DefaultTestTimeoutMs)]
    public async Task RegisterAndCrudTodoTasks_WorksEndToEnd()
    {
        await RegisterAndLoginAsync();

        await Expect(Page.Locator("h1")).ToContainTextAsync("My Tasks");

        // Create a new task
        await Page.Locator("button", new() { HasText = "Create Task" }).ClickAsync();
        var dialog = Page.Locator("app-todo-dialog");
        await Expect(dialog).ToBeVisibleAsync();

        var taskTitle = $"E2E Task {Guid.NewGuid():N}"[..20];
        await dialog.Locator("input[formcontrolname='title']").FillAsync(taskTitle);
        await dialog
            .Locator("textarea[formcontrolname='description']")
            .FillAsync("Verify full-stack CRUD flow.");
        await dialog.Locator("button[type='submit']").ClickAsync();
        await Expect(dialog).Not.ToBeVisibleAsync();

        var card = Page.Locator("mat-card.todo-card", new() { HasText = taskTitle });
        await Expect(card).ToBeVisibleAsync();
        await Expect(card.Locator(".status-badge")).ToContainTextAsync("Active");

        // Toggle completion
        await card.Locator("mat-checkbox input").ClickAsync();
        await Expect(card.Locator(".status-badge")).ToContainTextAsync("Completed");

        // Delete task via ConfirmDialogComponent
        await card.Locator("button[aria-label^='Options for']").ClickAsync();
        await Page.Locator("button[role='menuitem']", new() { HasText = "Delete" }).ClickAsync();
        var confirmDialog = Page.Locator("app-confirm-dialog");
        await Expect(confirmDialog).ToBeVisibleAsync();
        await confirmDialog.Locator("button", new() { HasText = "Delete" }).ClickAsync();
        await Expect(card).Not.ToBeVisibleAsync();
    }
}
