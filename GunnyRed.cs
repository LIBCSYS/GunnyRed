#:package Anthropic@13.23.0
#:property JsonSerializerIsReflectionEnabledByDefault=true
// File-based `dotnet publish` defaults to Native AOT, which strips the reflection
// metadata the Anthropic SDK's JSON serializer needs (ImmutableArray<MessageParam>).
// Turn AOT off; publish a self-contained single-file JIT binary instead.
#:property PublishAot=false
#:property SelfContained=true
#:property PublishSingleFile=true

using System;
using Anthropic;
using Anthropic.Models.Beta.Messages;

// Prompt comes from CLI args, or piped stdin, or a default — same idea as $prompt in zsh.
// An empty pipe (cron, CI, `< /dev/null`) falls through to the default instead of a 400.
string prompt =
    args.Length > 0 ? string.Join(' ', args)
    : Console.IsInputRedirected ? Console.In.ReadToEnd().Trim()
    : "";
if (string.IsNullOrWhiteSpace(prompt)) prompt = "USMC Word of the day";

// Zero-arg client: picks up `ant auth login` on your machine, or ANTHROPIC_API_KEY if set.
var client = new AnthropicClient();

var msg = await client.Beta.Messages.Create(new()
{
    Model = "claude-opus-5-5",
    MaxTokens = 2500,
    // Opus 5.5 thinks by default; `low` effort keeps a drill instructor punchy and cheap.
    OutputConfig = new() { Effort = Effort.Low },
    System = "You are Gunny Red, a senior Marine drill instructor — sharp, funny, "
           + "full of attitude, zero patience for slack. Stay in character. Keep it punchy.",
    Messages = [ new BetaUserMessageParam { Content = prompt } ],
    // If a safety classifier declines, let the API re-serve the request on a fallback model.
    Betas = ["server-side-fallback-2026-07-01"],
    Fallbacks = new Default(),
});

// A refusal is a normal 200 with empty content — read stop_reason before content.
if (msg.StopReason == "refusal")
{
    Console.Error.WriteLine($"Gunny declined to answer that one ({msg.StopDetails?.Category}).");
    return 1;
}

// Print just the text — the C# equivalent of `jq -r '.content[0].text'`.
foreach (var block in msg.Content)
    if (block.TryPickText(out var text))
        Console.WriteLine(text.Text);
return 0;
