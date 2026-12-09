# --status

`aiattentiondashboard --status` takes no arguments.

## What it shows

- The version of the AI Attention Dashboard.
- How to update, if NuGet has a newer version.
  The .NET tool gets a `dotnet tool update` command.
  The standalone download gets a link to the latest release.
  Either way, it also says to update the `/aiattentiondashboard` command from `--install`.
  If NuGet can't be reached, it says nothing about updating.
- Whether a dashboard server is running for the current directory, and if so, the HTML file it shows.

## What it tells Claude

- If running: keep the dashboard current with one dashboard subagent that stays alive for the whole session.
  Reuse it if there is one already; otherwise start one and have it run `aiattentiondashboard --skill`.
- If not running: ask the user whether to start it, and run `aiattentiondashboard --start` only if they say yes.

## Sample output

When running and up to date:

```
AI Attention Dashboard version 0.1.10
The AI Attention Dashboard is running at http://127.0.0.1:5123/
It shows the HTML file at: /path/to/project/.local/aiattentiondashboard/dashboard.html
Keep it current with one dashboard subagent that stays alive for the whole session.
If you already have one, keep messaging it; don't start another.
Otherwise start a background subagent on a small, fast model, and tell it to run `aiattentiondashboard --skill` and follow it.
Message it each time you start, ask, or finish something.
If you are that subagent, or can't start one, follow `aiattentiondashboard --skill` yourself.
```

When not running, with an update out (.NET tool):

```
AI Attention Dashboard version 0.1.9
Version 0.1.10 is available. Update with `dotnet tool update --global AIAttentionDashboard`.
After updating, run `aiattentiondashboard --install` and use it to update the /aiattentiondashboard command where it is already installed, so it matches the new version.
The AI Attention Dashboard is not running for this directory.
Ask the user whether to start it, and run `aiattentiondashboard --start` only if they say yes.
```

With an update out (standalone):

```
Version 0.1.10 is available. Download it from https://github.com/LearnWithLlew/AiAttentionDashboard/releases/latest and replace the `aiattentiondashboard` on your PATH.
```
