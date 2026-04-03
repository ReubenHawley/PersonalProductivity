# Tool Guide

## Endpoint Assumptions

- Default base URL: `http://127.0.0.1:8080`
- Default MCP path: `/mcp`
- Containerized default from Compose: `http://127.0.0.1:8081/mcp`

## Gmail Tools

### `gmail_list_messages`

- Use `query` with native Gmail search syntax such as `from:alice newer_than:7d label:inbox`.
- Use `labelIds` only after resolving labels with `gmail_list_labels`.
- Keep `maxResults` small during triage, then page if needed.

### `gmail_get_message`

- Use before drafting a reply so you can preserve thread context.
- Prefer the returned `threadId`, `Subject`, `From`, `To`, and decoded text body when summarizing or replying.

### `gmail_create_draft`

- Safe default for outbound email.
- Use `threadId` when replying in an existing conversation.
- Always provide a plain-text body; optional HTML can mirror the text if formatting matters.

### `gmail_send_message`

- Use only when the user explicitly asks to send now.
- For replies, reuse the relevant `threadId` from `gmail_get_message`.

### `gmail_move_message`

- Accepts label IDs or label names.
- `removeFromInbox=true` is effectively archive when no trash label is added.
- If a label cannot be resolved, the server throws and instructs the caller to use `gmail_list_labels`.

### `gmail_trash_message` and `gmail_delete_message_permanently`

- Trash first unless the user explicitly asks for irreversible deletion.

## Calendar Tools

### `calendar_list_calendars`

- Call this first when the user says “my work calendar”, “family calendar”, or similar.

### `calendar_list_events`

- Use ISO 8601 values for `timeMin` and `timeMax`.
- Use a narrow time window when checking availability.
- The server expands recurring events into single instances when listing because `SingleEvents=true` is enabled.

### `calendar_create_event`

- Timed events: use full ISO 8601 timestamps.
- All-day events: use `yyyy-MM-dd` for start and end, with an exclusive end date.
- Recurrence: pass strings like:
  - `RRULE:FREQ=WEEKLY;BYDAY=MO,WE,FR`
  - `RRULE:FREQ=MONTHLY;COUNT=6;BYDAY=2TU`
  - `EXDATE:20260410T140000Z`

### `calendar_update_event`

- Send the full desired event shape when updating, including recurrence.
- If recurrence is omitted, the event is treated as non-recurring by this server’s payload builder.

## Tasks Tools

### `tasks_list_task_lists`

- Use when there is no configured default task list or the user names a list vaguely.

### `tasks_list`

- Omit `taskListId` to let the server use the configured default or first available list.
- Use `includeCompleted=false` for a cleaner active-task view.

### `tasks_create` and `tasks_update`

- `due` should be ISO 8601.
- `status` is typically `needsAction` or `completed`.

## Safe Defaults

1. Draft instead of send.
2. Trash instead of permanent delete.
3. List before mutating.
4. Resolve names to IDs before guessing.