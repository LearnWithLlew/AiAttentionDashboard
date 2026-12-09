# Reporting bugs in the tools we build on

The dashboard opens itself in cmux and wmux, so it depends on their command-line tools.
When one of them gets something wrong or lacks something we need (a command that fails, a missing flag), report it, then work around it.

1. Search the tool's issues first, open and closed:
   `gh issue list --repo <owner/repo> --state all --search "<words>"`
   1. cmux: `manaflow-ai/cmux`
   1. wmux: `amirlehmam/wmux`
1. If it is already reported, comment on that issue to confirm it, rather than opening a duplicate.
1. Otherwise open a new issue with `gh issue create --repo <owner/repo>`.
1. Say what was done, what you expected, and what happened instead.
   Include the tool's version, the platform, and the exact commands involved.
1. Keep it to the bug: nothing private.
1. Sign it: `Written by Claude on behalf of Llewellyn`.
1. Add the issue link to the list below, and note the workaround in this file.

## Known issues

1. wmux: `new-surface` can't choose a pane, so the dashboard tab opens in the workspace's first unlocked pane instead of the pane `--start` ran in: [#494](https://github.com/amirlehmam/wmux/issues/494).
   Workaround: none yet; `--start` accepts whichever pane wmux picks.
