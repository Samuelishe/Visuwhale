# Configuration research — checked 2026-12-11

Primary sources consulted:

- [OpenAI AGENTS.md guidance](https://learn.chatgpt.com/docs/agent-configuration/agents-md):
  instructions load from root to working directory, deeper guidance wins, default combined
  size cap 32 KiB. Decision: concise root instructions with links, not duplicated giant context.
- [OpenAI iterative workflows](https://developers.openai.com/cookbook/examples/codex/iterating-development-workflows-with-codex):
  repository instructions and persistent project goals/context. Decision: separate contracts,
  architecture and executed verification so assumptions cannot masquerade as results.
- [GitHub VisualStudio.gitignore](https://github.com/github/gitignore/blob/main/VisualStudio.gitignore):
  build output, personal IDE files, packages and test output exclusions. Decision: adopt the
  relevant .NET/Rider patterns, keep intentional source images and lock/configuration files.
- [Avalonia.Headless.XUnit 12.2.1](https://www.nuget.org/packages/Avalonia.Headless.XUnit/12.2.1):
  package availability plus restored nuspec confirmed xunit.v3 dependency and compatible target.

Retrieval design: for this small repository, curated Markdown plus lexical source retrieval
provides inspectable paths/line numbers without an embedding service or generated index drift.
This is a project choice, not a claim that lexical search is universally best. If the corpus
grows, evaluate semantic retrieval using real project questions and citation correctness first.
