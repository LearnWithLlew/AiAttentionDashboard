# AIAttentionDashboard

## What it is

This is a CLI meant for Claude that allows for these main things:

1. Opens and refreshes an HTML page in a browser
1. Gives a mechanical help page for Claude
1. Gives a skill help page for Claude on how to interact with it
1. Reports its status and version, and how to update
1. Lets Claude install a `/aiattentiondashboard` command that starts it all

## Desktop layout

The goal is a desktop where Claude talks to the user in a small browser window on the right.
Claude shows only high-level action items there.
Each item must fit easily in the small window without scrolling.

The layout has four windows:

1. A Claude Code terminal fills the left half of the screen.
1. A PowerShell terminal sits at the top right.
1. The small dashboard browser sits in the middle right.
1. A second Claude Code terminal sits at the bottom right.

The dashboard browser is short and wide, about one fifth of the screen height.
It is the only window the user needs to glance at to know what needs attention.

## Claude's state

The dashboard always makes it clear which of these states Claude is in:

1. Working: Claude is busy on something, and the user doesn't need to act.
1. Waiting: Claude needs input from the user.
1. Done: Claude has finished, or is idle.

The user should be able to tell the state at a glance, without reading the page's text.

Claude shows the state in the HTML it writes; the tool doesn't track it.
The `--skill` page tells Claude how to show each state.

## HTML file location

The HTML page lives at `.local/aiattentiondashboard/dashboard.html`, relative to the folder where `--start` runs.
The `.local/` folder is listed in `.gitignore`, so the page is never committed.
`--start` should give a message to Claude saying where the HTML file is located.

## Basics

```
aiattentiondashboard --start
```

This starts in this folder if it's not already started, and launches the HTML page in a browser.
Inside cmux, it opens the page as a new browser tab in the pane it was run from.
Inside wmux, it opens the page as a new browser tab too, but wmux puts it in the workspace's first unlocked pane (see [the known issues](processes/upstream-bugs.process.md#known-issues)).
If a browser tab is already showing the dashboard, it reuses that tab instead of opening a new one.

It also gives a small prompt back to Claude so that it understands how to get more information about where the HTML file it reads comes from.

```
--refresh
```



Refreshes the HTML page in the browser to show the latest content.



```
--stop
```

Stops the server.
Any open dashboard tab notices the server is gone and closes itself.


```
--size
```

Queries the size of the current window, so Claude can generate a page that fits in that space.

```
--help
```

```
--skill
```

Gives a skill page to Claude on how to effectively create things for the user.

```
--status
```

Shows the version, how to update if a newer one is out, and whether the dashboard is running in this folder.
Then tells Claude what to do next: `--start` if it isn't running, or hand it to a `--skill` subagent if it is.
See `flags/flag.status.md`.

```
--install
```

Prints instructions for Claude (or any AI agent) to install the `/aiattentiondashboard` command, its own way.
It asks the user whether to install for this folder or globally.
The command's contents come from `processes/aiattentiondashboard.startup.process.md`, built into each release.
See `flags/flag.install.md`.

```
--speak
```

Planned, not built yet.

Allows Claude to speak out loud the content of the HTML page.

- On Mac, pipe the text to `say`.
- On Windows, use PowerShell's speech synthesizer.
- A hush setting silences it until someone turns it back on.
  While hushed, `--speak` does nothing.
  Hush applies to the current folder only, like the rest of the dashboard.
