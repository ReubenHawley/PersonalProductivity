---
description: Develop a user story following the best practices flow
agent: build 
---

# Workflow
1) Start off fetching a high priority ticket from the projects planboard 
2) Assign the issue to me and change the status to in progress
3) Create a separate worktree for your changes so that you dont interfere with work done by others 
4) Read the ticket and the documentation in the documents folder carefully
5) Confer with the software architect and use the planner agent to create a plan to solve the ticket and use the spec-writer skill
6) Use the QA Engineer agent to Assess the acceptance criteria to write unit/integration/regression tests  
7) Implement the changes to realise the user story making the smallest possible change at any given time
8) Request the QA Engineer to review your work
    8.1) If all tests are passing and acceptance criteria is met, have the review agent assess your git diffs
    8.2) If tests are not passing, go back to step 7 and revise your work, use the debug agent if you need to
    8.3) Fix any issues or feedback the QA Engineer agent has for you
10) Work is done when the following are met:
- When acceptance criteria is met
- tests are passing
- the project builds successfully 
- all feedback from QA Engineer agent has been handled
11) Commit your work with a meaningful commit message 
12) Create a pull request for a human to review

# Final step 
12) Write a reflection report using the reflection skill and append to the reflections.md file


# Skills
- dev-git-workflow : for all devops related info or way of working
