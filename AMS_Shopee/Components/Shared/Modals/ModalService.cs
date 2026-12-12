// This is ModalService, one service and one <ModalHost/> for every dialog in the app.
// I register it with builder.Services.AddScoped<ModalService>(); (scoped means one per circuit)
// and put <ModalHost /> once in MainLayout.razor.
//
// How I use it from a component:
//   if (await Modal.ConfirmAsync("Remove item?", "Ballpen will be removed from your cart.",
//                                "Remove item", variant: ModalVariant.Danger)) { ... }
//   var reason = await Modal.PromptAsync("Reject RIS 2026-10-0004", "Tell the office what to fix.",
//                                        "Reason", "Reject request", minLength: 10);
//   Modal.Success("Delivery recorded", "Stock went up by 20 reams.");   // a check, closes by itself after 3 seconds
//   Modal.Fail("Couldn't save", "Check your connection and try again.");  // an X, closes by itself after 3 seconds
//   await Modal.ShowComponentAsync<LoginForm>("Log in to continue",
//                                        new() { ["ReturnUrl"] = "/" + Nav.ToBaseRelativePath(Nav.Uri), ["PendingItemId"] = id });

using Microsoft.AspNetCore.Components;

namespace AMS_Shopee.Components.Shared.Modals;

public enum ModalVariant { Neutral, Info, Success, Warning, Danger }
public enum ModalSize { Small, Medium, Large, ExtraLarge }

public sealed class ModalOptions
{
    public required string Title { get; init; }
    public string? Message { get; init; }
    public RenderFragment? Body { get; init; }            // extra content inside the modal (like the RIS summary)
    public ModalVariant Variant { get; init; } = ModalVariant.Neutral;
    public ModalSize Size { get; init; } = ModalSize.Medium;

    public string ConfirmText { get; init; } = "OK";
    public string? CancelText { get; init; }               // null means it's just an alert with one button
    public bool DismissOnBackdrop { get; init; } = true;   // I set this to false for delete and long forms

    // Prompt mode (like typing a rejection reason)
    public bool ShowTextInput { get; init; }
    public string? InputLabel { get; init; }
    public string? InputPlaceholder { get; init; }
    public int InputMinLength { get; init; }
    public int InputMaxLength { get; init; } = 1000;

    /// Optional work that runs when Confirm is clicked. Return null to close the modal,
    /// or an error message to keep it open and show the error inside.
    /// I use this so "Approve request?" can show a spinner and show errors right there.
    public Func<string?, Task<string?>>? OnConfirmAsync { get; init; }

    /// Set for the check (Success) and the X (Danger): the box has no buttons and closes by itself after this long.
    public TimeSpan? CloseAfter { get; init; }

    // Custom component mode (login form, suggestion form, item details)
    public Type? ComponentType { get; init; }
    public IDictionary<string, object?>? ComponentParameters { get; init; }
}

public sealed record ModalResult(bool Confirmed, string? Text = null, object? Data = null)
{
    public static ModalResult Cancel { get; } = new(false);
    public static ModalResult Ok(object? data = null) => new(true, Data: data);
}

/// I pass this down to custom modal content so it can close itself:
///   [CascadingParameter] public ModalInstance Instance { get; set; } = default!;
///   Instance.Close(ModalResult.Ok());
public sealed class ModalInstance
{
    private readonly ModalService _owner;
    internal ModalInstance(ModalService owner, ModalOptions options) { _owner = owner; Options = options; }

    public Guid Id { get; } = Guid.NewGuid();
    public ModalOptions Options { get; }
    internal TaskCompletionSource<ModalResult> Tcs { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public void Close(ModalResult result) => _owner.Close(this, result);
    public void Cancel() => _owner.Close(this, ModalResult.Cancel);
}

public sealed class ModalService
{
    private readonly List<ModalInstance> _stack = [];
    public IReadOnlyList<ModalInstance> Open => _stack;
    public event Action? Changed;

    public Task<ModalResult> ShowAsync(ModalOptions options)
    {
        var m = new ModalInstance(this, options);
        _stack.Add(m);
        Changed?.Invoke();
        return m.Tcs.Task;
    }

    internal void Close(ModalInstance m, ModalResult result)
    {
        if (!_stack.Remove(m)) return;
        m.Tcs.TrySetResult(result);
        Changed?.Invoke();
    }

    internal void CancelAll()
    {
        foreach (var m in _stack.ToArray()) m.Tcs.TrySetResult(ModalResult.Cancel);
        _stack.Clear();
    }

    // Shortcut methods

    public async Task<bool> ConfirmAsync(string title, string message,
        string confirmText = "Continue", string cancelText = "Cancel",
        ModalVariant variant = ModalVariant.Warning, RenderFragment? body = null,
        Func<string?, Task<string?>>? onConfirmAsync = null)
        => (await ShowAsync(new()
        {
            Title = title, Message = message, Body = body, Variant = variant,
            ConfirmText = confirmText, CancelText = cancelText,
            DismissOnBackdrop = variant != ModalVariant.Danger,
            OnConfirmAsync = onConfirmAsync,
        })).Confirmed;

    public Task AlertAsync(string title, string message, ModalVariant variant = ModalVariant.Info,
        string buttonText = "OK")
        => ShowAsync(new() { Title = title, Message = message, Variant = variant, ConfirmText = buttonText });

    /// How long the check and the X stay up.
    public static readonly TimeSpan ResultTime = TimeSpan.FromSeconds(3);

    /// A check that draws itself and closes by itself after 3 seconds. The page doesn't wait for it.
    public void Success(string title, string? message = null) => ShowResult(ModalVariant.Success, title, message);

    /// An X that draws itself and closes by itself after 3 seconds. The page doesn't wait for it.
    public void Fail(string title, string? message = null) => ShowResult(ModalVariant.Danger, title, message);

    private void ShowResult(ModalVariant variant, string title, string? message)
    {
        // Success("Settings saved. New requisitions use them from now on.") shows the first sentence as the
        // title and the rest under it, so a service's message can be passed as it is
        if (message is null && FirstSentenceEnd(title) is var cut and > 0)
            (title, message) = (title[..cut], title[(cut + 2)..]);
        title = title.TrimEnd('.');

        // A new result replaces the one still showing, so they don't pile up
        foreach (var old in _stack.Where(m => m.Options.CloseAfter is not null).ToArray()) Close(old, ModalResult.Cancel);
        _ = ShowAsync(new()
        {
            Title = title, Message = message, Variant = variant,
            ConfirmText = "", CloseAfter = ResultTime,
        });
    }

    public Task WarningAsync(string title, string message) => AlertAsync(title, message, ModalVariant.Warning, "Got it");

    /// Where the first sentence ends: a ". " followed by a capital letter (so "Stock no. 5" isn't cut).
    private static int FirstSentenceEnd(string text)
    {
        for (var i = text.IndexOf(". ", StringComparison.Ordinal); i > 0; i = text.IndexOf(". ", i + 1, StringComparison.Ordinal))
        {
            if (i + 2 < text.Length && char.IsUpper(text[i + 2])) return i;
        }
        return -1;
    }

    public async Task<string?> PromptAsync(string title, string message, string inputLabel,
        string confirmText, int minLength = 0, ModalVariant variant = ModalVariant.Danger,
        string? placeholder = null, Func<string?, Task<string?>>? onConfirmAsync = null)
    {
        var r = await ShowAsync(new()
        {
            Title = title, Message = message, Variant = variant,
            ShowTextInput = true, InputLabel = inputLabel, InputPlaceholder = placeholder,
            InputMinLength = minLength, ConfirmText = confirmText, CancelText = "Cancel",
            DismissOnBackdrop = false, OnConfirmAsync = onConfirmAsync,
        });
        return r.Confirmed ? r.Text : null;
    }

    public Task<ModalResult> ShowComponentAsync<TComponent>(string title,
        Dictionary<string, object?>? parameters = null, ModalSize size = ModalSize.Medium)
        where TComponent : IComponent
        => ShowAsync(new()
        {
            Title = title, Size = size,
            ComponentType = typeof(TComponent), ComponentParameters = parameters,
            CancelText = null, ConfirmText = "",   // the content has its own buttons
        });
}
