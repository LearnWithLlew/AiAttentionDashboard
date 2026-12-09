# Install the /aiattentiondashboard command

1. Ask the user: install it for this directory only, or globally?
1. Install a command or skill named `aiattentiondashboard`, the way you (the AI agent) do it.
   Describe it as: "Start the AI Attention Dashboard, or do nothing if it is already running."
   Use everything below the line as its instructions.

---

# AI Attention Dashboard startup

Get the dashboard running and kept current.
Running it twice changes nothing.

## Steps

1. Run `aiattentiondashboard --status`.
1. If a newer version is out, update the tool, then update this command as `--status` says.
1. If the dashboard is not running, run `aiattentiondashboard --start`.
   Don't ask first: the user asked for it by running this command.
1. If you don't already have a dashboard subagent, start one, as `aiattentiondashboard --skill` describes.
