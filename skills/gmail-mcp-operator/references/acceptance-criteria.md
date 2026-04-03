# Acceptance Criteria: gmail-mcp-operator

**Server**: Gmail MCP Server in this repository
**Purpose**: Validate safe and effective agent usage of Gmail, Calendar, and Tasks tools

---

## 1. Safe Email Handling

### 1.1 Draft by Default

#### Correct

Use `gmail_create_draft` when the user asks to prepare or compose an email unless they explicitly say to send it now.

#### Incorrect

Use `gmail_send_message` for every outbound email without checking whether immediate sending was requested.

### 1.2 Resolve Thread Context Before Replying

#### Correct

Call `gmail_get_message`, extract `threadId`, then draft or send the reply into that thread.

#### Incorrect

Reply to an email without first reading the message or retrieving its `threadId`.

## 2. Label-Aware Message Moves

### 2.1 Inspect Labels First

#### Correct

Call `gmail_list_labels` before using `gmail_move_message` when label names or IDs are not already known.

#### Incorrect

Guess label IDs or invent label names.

## 3. Calendar Event Accuracy

### 3.1 Use RFC 5545 Recurrence

#### Correct

Pass recurrence as explicit strings such as `RRULE:FREQ=WEEKLY;BYDAY=MO,WE,FR`.

#### Incorrect

Pass recurrence as natural language such as “every Monday and Wednesday forever”.

### 3.2 Respect All-Day End Semantics

#### Correct

Treat all-day event end dates as exclusive when calling `calendar_create_event` or `calendar_update_event`.

#### Incorrect

Use the same start and end date for a one-day all-day event without considering exclusivity.

## 4. Task List Resolution

### 4.1 Discover Lists Before Guessing

#### Correct

Call `tasks_list_task_lists` when the task list is ambiguous.

#### Incorrect

Assume a task list ID exists from user wording alone.

## 5. Error Recovery

### 5.1 OAuth Recovery

#### Correct

If a tool call fails due to Google OAuth revocation, retry after the server clears the cached token and restarts OAuth.

#### Incorrect

Continue issuing tool calls without acknowledging `invalid_grant` or required re-authentication.