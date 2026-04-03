---
name: gmail-mcp-operator
description: |
  Gmail, Google Calendar, and Google Tasks operations through the Gmail MCP server.
  Use when an agent needs to triage inbox messages, inspect labels, draft or send email,
  move or delete messages, create or update calendar events including recurring events,
  or list/create/update/delete Google Tasks.
  Triggers: "gmail mcp", "triage inbox", "draft email", "reply to thread",
  "calendar event", "recurring meeting", "google tasks", "inbox zero".
---

# Gmail MCP Operator

Use this skill when working against the MCP endpoint exposed by this repository. It is optimized for safe, task-oriented use of Gmail, Calendar, and Tasks.

## Before Use

1. Confirm the server is reachable at `http://127.0.0.1:8080/mcp` unless the host config was overridden.
2. Expect the first Gmail, Calendar, or Tasks call to trigger browser-based Google OAuth.
3. If a call fails with `invalid_grant`, retry once after the server clears the token cache and restarts OAuth.
4. Ignore `prompts/list` and `resources/list` warnings from generic MCP clients if the server tools still work. This server implements tools, not prompt or resource handlers.

## Operating Rules

1. Prefer read operations before destructive or user-visible mutations.
2. For email composition, default to `gmail_create_draft` unless the user clearly wants immediate send.
3. For permanent deletion, use `gmail_delete_message_permanently` only when bypassing Trash is intentional.
4. Resolve labels, calendars, and task lists before guessing IDs or names.
5. For all-day calendar events, remember Google Calendar treats the end date as exclusive.
6. For recurring calendar events, pass RFC 5545 strings such as `RRULE:FREQ=WEEKLY;BYDAY=MO,WE,FR`.

## Core Workflows

### Gmail

- Triage inbox: `gmail_list_messages` -> `gmail_get_message` -> `gmail_move_message` or `gmail_trash_message`
- Draft a reply: `gmail_get_message` -> extract `threadId` -> `gmail_create_draft`
- Send a message now: `gmail_send_message`
- Move by label name safely: `gmail_list_labels` -> `gmail_move_message`

### Calendar

- Inspect calendars: `calendar_list_calendars`
- Check availability or existing events: `calendar_list_events`
- Create a meeting: `calendar_create_event`
- Update a meeting or recurrence: `calendar_update_event`
- Delete a meeting: `calendar_delete_event`

### Tasks

- Discover task lists: `tasks_list_task_lists`
- Review tasks: `tasks_list`
- Capture a new task: `tasks_create`
- Update status, notes, or due date: `tasks_update`
- Remove a task: `tasks_delete`

## Tool Selection

| Outcome | Preferred Tool | Notes |
|---------|----------------|-------|
| Find candidate emails | `gmail_list_messages` | Use Gmail search syntax in `query` when possible |
| Read full email body | `gmail_get_message` | Returns headers plus decoded text and HTML |
| Inspect available labels | `gmail_list_labels` | Use before moving by label name |
| Draft new or reply email | `gmail_create_draft` | Safer default than immediate send |
| Send immediately | `gmail_send_message` | Use only when user intent is explicit |
| Archive or relabel | `gmail_move_message` | `removeFromInbox=true` archives from inbox |
| Soft-delete email | `gmail_trash_message` | Recoverable in Gmail Trash |
| Hard-delete email | `gmail_delete_message_permanently` | Irreversible |
| Find calendars | `calendar_list_calendars` | Use when calendar ID is not known |
| Find events | `calendar_list_events` | Supports search and time window filtering |
| Create recurring event | `calendar_create_event` | Pass `recurrenceRules` array |
| Update recurrence | `calendar_update_event` | Replaces event recurrence payload |
| Find task lists | `tasks_list_task_lists` | Needed when list ID is ambiguous |
| Manage tasks | `tasks_create`, `tasks_update`, `tasks_delete` | Omit `taskListId` to use default or first list |

## Common Pitfalls

1. Do not guess Gmail label IDs. Names are accepted, but resolve them first.
2. Do not send calendar recurrence as natural language. Convert it to RFC 5545 strings.
3. Do not assume all-day events use inclusive end dates.
4. Do not call `tasks_create` with a guessed list ID when `tasks_list_task_lists` can resolve it first.
5. Do not use permanent deletion for routine cleanup.

## Reference Files

| File | Contents |
|------|----------|
| [references/tools.md](references/tools.md) | Tool parameter guidance and safe defaults |
| [references/workflows.md](references/workflows.md) | End-to-end agent playbooks for common tasks |
| [references/acceptance-criteria.md](references/acceptance-criteria.md) | Correct and incorrect usage patterns |