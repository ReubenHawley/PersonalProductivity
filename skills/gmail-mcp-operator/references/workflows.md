# Workflows

## Inbox Triage

1. Call `gmail_list_messages` with a narrow Gmail query.
2. For shortlisted items, call `gmail_get_message`.
3. Summarize findings for the user.
4. If cleanup is requested, call `gmail_move_message` or `gmail_trash_message`.

## Draft a Reply

1. Call `gmail_get_message` for the target email.
2. Extract sender, subject, and `threadId`.
3. Draft the response with `gmail_create_draft` using the existing `threadId`.
4. Return the draft ID and a short summary.

## Schedule a Recurring Meeting

1. Call `calendar_list_calendars` if the target calendar is unclear.
2. Optionally call `calendar_list_events` to inspect the time window.
3. Call `calendar_create_event` with attendee emails and `recurrenceRules`.
4. Report the event ID, recurrence rules, and resolved calendar.

Example recurrence payloads:

- Weekly: `['RRULE:FREQ=WEEKLY;BYDAY=MO,WE,FR']`
- Weekly until date: `['RRULE:FREQ=WEEKLY;BYDAY=TU;UNTIL=20260630T235959Z']`
- Monthly with exclusion: `['RRULE:FREQ=MONTHLY;BYDAY=2TU', 'EXDATE:20260512T150000Z']`

## Update an Existing Event

1. Use `calendar_list_events` to find the event if the ID is unknown.
2. Call `calendar_update_event` with the full replacement state.
3. Include `recurrenceRules` if the event should remain recurring.

## Capture Follow-Up Tasks From Email

1. Call `gmail_get_message`.
2. Extract action items.
3. If task list choice is unclear, call `tasks_list_task_lists`.
4. Create one or more tasks with `tasks_create`.

## Clean Up Mail Safely

1. Resolve labels with `gmail_list_labels`.
2. Archive with `gmail_move_message(removeFromInbox=true)` before considering deletion.
3. Use `gmail_delete_message_permanently` only with explicit irreversible intent.