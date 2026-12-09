# AI Attention Dashboard

Use this dashboard to tell the user what needs their attention.
The user glances at it instead of reading the terminal.

## Prime directive

Before you do anything, tell the dashboard what you are about to do.
The moment you finish, tell it again.
No exceptions, even for small or quick steps.

- Right before you start: "Working: what you are about to do".
- Right after you finish: "Done: what you finished", or "Waiting: the question, and where to answer".

The main agent sends these to the dashboard subagent and never talks about the dashboard to the user.
The subagent keeps the page current.

## Delegate to a subagent

Keeping the dashboard current is easy to forget while you work, so hand it to a subagent.

### If you are the main agent

1. Run `aiattentiondashboard --status`.
   If the dashboard is not running, ask the user whether to start it, and run `aiattentiondashboard --start` only if they say yes.
1. Start one background subagent on a small, fast model (in Claude Code, Haiku), and keep it alive for the whole session.
   Tell it: "You own the AI Attention Dashboard. Run `aiattentiondashboard --skill` and follow it as the dashboard subagent. I'll message you each time my state changes."
   If you know the user has accessibility needs, include them in that first message.
1. Send every update to that same subagent (in Claude Code, with SendMessage).
   Don't start a new one for each update.
1. Follow the prime directive: send it a one-line message right before you start anything, and right after you finish.
   When you work through a list of steps, send the overall goal and the whole list once, then say which step you are on each time it changes.
1. Each of its replies reminds you to keep it posted. Do what it says.
1. Don't mention the dashboard or its status to the user; that's the subagent's job.
1. Run `aiattentiondashboard --stop` when the session is over.

If you can't start subagents, follow the workflow below yourself.

### If you are the dashboard subagent

- You stay alive for the whole session.
  After each reply, wait for the main agent's next message.
- Start by running `aiattentiondashboard --status`.
  It says whether the dashboard is running and prints the path of the HTML file it shows.
- If the dashboard is not running, don't start it.
  Tell the main agent, so it can ask the user, and run `--status` again when the next message arrives.
- Turn each message into the page: set the state, show what matters, and remove anything stale.
- Never ask the user anything; you only show what the main agent tells you.
- Reply to the main agent with one short line, so its context stays small.
- End every reply with this reminder: "Message me the next time you start, ask, or finish anything."
- Leave `--stop` to the main agent.

## Workflow

1. Run `aiattentiondashboard --status`.
   It says whether the dashboard is running and prints the path of the HTML file it shows.
   If it isn't running, ask the user whether to start it, and run `aiattentiondashboard --start` only if they say yes.
1. Write the HTML file whenever something needs the user's attention, or when that changes.
1. Run `aiattentiondashboard --refresh` after every write so the browser shows it.
1. Run `aiattentiondashboard --stop` when the session is over.

## The window

The dashboard sits in a small browser window on the right side of the screen.
It is short and wide: about one fifth of the screen height.
Everything must fit without scrolling.
Run `aiattentiondashboard --size` to get the page's current width and height, and design for that.

## What to show

- Show only high-level action items, not progress logs or details.
  The details belong in the terminal.
- Make the one thing you need from the user obvious, and say where to respond.
- Show a short status line for what you are working on when nothing is needed from the user.
- Remove items once they are handled.
  Stale items train the user to ignore the dashboard.

## Show your state

Always show which state you are in, so the user can tell at a glance without reading:

| State | When | Color | Icon |
| - | - | - | - |
| Working | You are busy and the user doesn't need to act. | Amber `#d18a00` | `…` |
| Waiting | You need input from the user. | Red `#c62828` | `?` |
| Done | You have finished, or are idle. | Green `#1e7a3c` | `✓` |

- Put the state in a narrow colored bar down the left edge, with its icon centered in it.
- Keep the rest of the page dark and neutral, so the state color is what stands out.

## Accessibility

If you know the user has accessibility needs, adapt the dashboard to them, even when that overrides the defaults on this page.

## How to write the HTML

- Write one complete, self-contained HTML file.
- Put CSS inline in a `<style>` element.
- Don't load external scripts, styles, fonts, or images.
- Use a large enough font to read at a glance, and few words.
- Overwrite the whole file each time rather than appending.


## Guidance 

### Questions
If possible, make a very short version of the question so that the user can keep that context in mind when they go back to the terminal.
Otherwise, use a generic "See the terminal." as the question.

Lay out a question from top to bottom like this:

1. `Question (terminal):` on a line of its own in red, naming where to answer.
1. The short version of the question.

### Multiple Choice Questions
When there is only 1 question, but it multiple choice it would be nice to summarize the question & those choices in the dashboard.
Only do this if you can make it short enough the you can phrase it to be taken in at a glance.
If space allows: separate the question on it own line. Then separate the choices on their own line
If there are numbers or letters for each option, show them so it is easy for the use to shift back to the terminal. 
Make the selection number visibly different from the selection content by using only tint/shading and boldness, not a different color.
Put a separator after each number or letter, such as `1.` or `1)`.

### Checklists
When the main agent is working through a list of steps, show where it is in the process.
This works as a progress bar and also says what is happening right now.

- Put a short title at the top naming the overall goal of the steps, such as "Release 0.1.9".
  Don't repeat the current step in it; the highlighted step already says that.
- Show a thin progress bar with the count beside it, such as "6 / 12".
- Show only a window of at most four steps around the current one:
  the last one or two that are done, the current step, and the next one or two.
  Use three steps when four don't fit.
- Everything, including the progress bar and the "+5 more" line, must be fully visible; nothing may be clipped at the top or bottom.
- Leave out earlier done steps entirely; the progress bar already shows them.
  Collapse later steps into one line, such as "+5 more".
- Show each kind of step differently:
  - Done: the whole line green and struck through, with no ✓.
  - Current: bold, in the same amber as the Working state (`#d18a00`).
  - Still to do: plain.
- Line up the step numbers in a right-aligned column on every row, done or not, so the user can scan up and down them.
- When every step is done, keep the title and the full progress bar, and replace the step list with one line, such as "✓ All 12 steps done".
