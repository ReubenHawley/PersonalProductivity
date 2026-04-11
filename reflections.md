# Reflections
This file contains structured STARR reflections written after tasks to capture learnings, decisions, and reproducible state.

## add-qa-engineer-agent - 2026-04-11T14:41:23+02:00

### Situation
I needed to add a new `qa-engineer` agent to a repository of agent definitions and ground the instructions in current QA best practices. The repo already contained generic and specialist agent files plus local QA reference material, and `mcp/mcp.json` listed `context7` as a configured MCP server.

### Task
I needed to create a QA agent definition that covers spec-based test design, frontend and backend testing, validation of code written by human and agentic developers, and actionable feedback workflows.

### Action
I inspected the repository structure and existing agent formats under `agents/`.
I verified that `context7` is configured in `mcp/mcp.json`, then checked whether it was exposed in the current session. It was not available through the MCP resource interface, so I used web research plus repo-local QA references instead.
I reviewed local QA guidance in `skills/qa-analysis` for role definition, test planning, frontend automation, API testing, CI placement, accessibility, and observability.
I reviewed current external guidance covering Playwright best practices, FastAPI async testing, MDN keyboard accessibility guidance, and test-layer balance guidance.
I added `agents/qa-engineer.agent.md` with mission, operating principles, workflows, frontend and backend expectations, feedback rules, and output expectations.
I updated `README.md` so QA engineering is called out explicitly in the repo summary.

### Result
I created a new QA agent definition and updated the repo overview text. The new agent instructs the model to use `context7` and `web` for current framework guidance, emphasizes thin E2E coverage with stronger lower-layer coverage, includes accessibility and OWASP-aware API checks, and requires evidence-based defect reporting.

### Reflection
I assumed the agent list was implicit through files in `agents/`, because the repo did not have a separate manifest for agents. Updating `README.md` was the smallest useful discoverability change. I also learned that a server being present in `mcp/mcp.json` does not guarantee it is exposed through the current Codex MCP tool surface, so I should verify tool availability early when the user explicitly asks for a specific MCP source.

### State & Artifacts
- Files changed: `agents/qa-engineer.agent.md`, `README.md`, `reflections.md`
- Commands run: `find`, `grep`, `sed`, `git status`, `git ls-files`, `date`
- Links/IDs (PRs, tickets, runs): none
- Outputs produced: new QA agent definition and repo reflection entry

### Next-Time Rules
- If a user explicitly asks for a named MCP source, then I will verify that source is actually exposed in the current session before relying on it.
- If a repo stores agent definitions as files without a manifest, then I will update both the new file and the nearest discoverability surface, such as `README.md`, when adding a new agent.
