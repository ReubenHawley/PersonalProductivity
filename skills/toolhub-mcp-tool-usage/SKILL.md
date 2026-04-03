---
name: toolhub-mcp-tool-usage
description: "Use when working with a ToolHub gateway MCP server that exposes exactly three public tools: `search_tools`, `get_tool_metadata`, and `execute_tool`. Apply this skill when an agent needs to discover a relevant downstream tool from indexed metadata, inspect the normalized or raw metadata for a known `toolId`, validate schema or ownership before execution, or execute a known indexed tool directly without searching first."
---

# ToolHub MCP Tool Usage

ToolHub exposes a fixed three-tool MCP contract. Treat it as two distinct activities:

- discovery and inspection over indexed metadata
- execution by exact `toolId`

Do not execute by `toolName`. Execution resolves by indexed `toolId`.

## Workflow Decision Tree

1. If you already have the exact `toolId` and know the argument shape, call `execute_tool` directly.
2. If you already have the exact `toolId` but need to confirm schema, health, or ownership, call `get_tool_metadata` first.
3. If you do not know which tool to use, call `search_tools`.
4. After `search_tools`, either:
   - execute the chosen result directly when the match is obvious and `inputSchemaSummary` is sufficient
   - call `get_tool_metadata` when you need the raw definition, annotations, or a safer schema check
5. Use `includeUnavailable=true` only for debugging or diagnosis.

## Tool Semantics

### `search_tools`

Use to find candidate tools from indexed metadata only. Search does not perform live downstream discovery during the request.

Inputs:

- `query` required
- `topK` optional, default `10`
- `serverIds` optional list of server GUID strings
- `tags` optional list of tags
- `includeUnavailable` optional, default `false`

Read these fields first:

- `toolId`: required for later metadata lookup or execution
- `toolName`, `title`, `description`: basic relevance check
- `score` and `scoreBreakdown`: ranking signal, not a guarantee
- `inputSchemaSummary`: quick read on required arguments
- `healthState` and `isAvailable`: execution readiness
- `authRequired`: downstream access hint

### `get_tool_metadata`

Use to inspect a specific indexed tool in detail. `toolId` must be a valid GUID string.

Prefer this call when you need:

- `rawToolDefinitionJson`
- `normalizedMetadataJson`
- `annotationsJson`
- `inputSchemaSummary` beyond the search snippet
- `healthState`, `isAvailable`, or `lastSyncTimestamp`

### `execute_tool`

Use to invoke the downstream tool that owns the indexed `toolId`. `toolId` must be a valid GUID string.

Inputs:

- `toolId` required
- `arguments` required object
- `timeoutMs` optional, default `30000`

Read these response fields:

- `isError`
- `statusCode`
- `responseSummary`
- `rawResponseJson`
- `traceId`

Execution is deterministic by `toolId`. Do not search again inside the execution flow.

## Operating Rules

Use this default sequence:

1. Search only when the correct `toolId` is not already known.
2. Carry forward the returned `toolId` unchanged.
3. Inspect metadata before execution when argument shape, server ownership, or health is uncertain.
4. Execute by `toolId`, never by `toolName`.

Keep these constraints in mind:

- Search results are filtered by availability and server health by default.
- A known tool may be absent from default search results if it is unavailable or on a degraded, unhealthy, or disabled server.
- `includeUnavailable=true` is for diagnosis, not normal routing.
- A failed `execute_tool` call can still return useful gateway output, including `traceId` and status.

## Minimal Patterns

Search:

```json
{
  "query": "find a tool that searches product docs",
  "topK": 5
}
```

Inspect metadata for a known tool:

```json
{
  "toolId": "00000000-0000-0000-0000-000000000000"
}
```

Execute directly when the exact tool is already known:

```json
{
  "toolId": "00000000-0000-0000-0000-000000000000",
  "arguments": {
    "query": "Azure Functions deployment",
    "count": 3
  },
  "timeoutMs": 30000
}
```

## Decision Heuristics

Execute immediately after search when:

- the top result is clearly correct
- `inputSchemaSummary` already tells you the needed arguments
- the task is routine and low risk

Call metadata before execution when:

- several candidates are close
- argument names or required fields are unclear
- annotations or raw definition may change how you call the tool
- you need to confirm the owning server or current health state

Skip search entirely when:

- the user or prior workflow already provides the exact `toolId`
- your agent has persisted the correct `toolId` from an earlier ToolHub interaction
