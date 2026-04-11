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

## qa-engineer-skill-routing - 2026-04-11T17:14:32+02:00

### Situation
I needed to update the QA engineer agent so it knows when to reference the repo's QA skills instead of relying on generic QA instincts. The repository already had a dedicated `agents/qa-engineer.agent.md` file plus multiple `skills/qa-*` definitions, and there was also a matching local agent file under `/mnt/c/Users/reube/.config/opencode/agents/qa-engineer.md`.

### Task
I needed to search the QA skills, extract their intended use cases, and encode that routing logic into the QA engineer prompt in a way that is explicit, minimal, and easy to follow during future tasks.

### Action
I inspected `agents/qa-engineer.agent.md` and the matching local Opencode agent file.
I enumerated the QA-focused skills under `skills/qa-*` and read their descriptions and "when to use" guidance, including `qa-testing`, `qa-api-testing-contracts`, `qa-debugging`, `qa-observability`, `qa-resilience`, `qa-refactoring`, `qa-docs-coverage`, `qa-agent-testing`, and `qa-analysis`.
I also checked existing agent-writing style in `agents/scaffolder.agent.md` so the new section would fit the repo's agent conventions.
I inserted a new `## Skills Reference` section and `### Skill Routing Rules` block into both QA agent files.
After patching, I noticed mixed line endings and normalized both QA agent files back to CRLF to match the existing repo file format.

### Result
The QA engineer agent now has an explicit routing table for every QA skill in the repo plus a small set of pairing rules. The prompt now makes `qa-testing` the default entry point, distinguishes specialist triggers like contracts, resilience, observability, debugging, docs coverage, and agent evaluation, and warns against loading every QA skill by default.

### Reflection
I assumed the repo copy and the Opencode copy of the QA agent should stay aligned because they were identical and both were open in the working context. That was the right call here. I also hit a practical formatting issue: `apply_patch` introduced mixed line endings into CRLF files, so checking file encoding after edits is worth doing when agent or markdown files come from a Windows-oriented workspace.

### State & Artifacts
- Files changed: `agents/qa-engineer.agent.md`, `reflections.md`, `/mnt/c/Users/reube/.config/opencode/agents/qa-engineer.md`
- Commands run: `find`, `grep`, `sed`, `file`, `git diff --ignore-cr-at-eol`, `date`, `perl`
- Links/IDs (PRs, tickets, runs): none
- Outputs produced: QA skill routing section in both QA agent files

### Next-Time Rules
- If an agent prompt needs to route to repo-local skills, then I will search `skills/` first and encode the routing table explicitly instead of leaving it implicit.
- If I patch CRLF markdown files in this workspace, then I will verify and normalize line endings before I finish.
