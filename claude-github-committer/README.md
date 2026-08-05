Claude → GitHub Committer (GitHub App)

Overview
A minimal Node.js Express middleware that accepts JSON output (e.g., from Claude) and commits files to a GitHub repository using a GitHub App installation token. The GitHub App approach is recommended: least privilege, auditable, and revocable.

Environment
Create a GitHub App and install it on the target repo. Populate these env vars (examples in .env.example):
- GITHUB_APP_ID
- GITHUB_PRIVATE_KEY (PEM content; newlines preserved or use a file and load at runtime)
- GITHUB_INSTALLATION_ID (optional: the installation id; the app can list installations instead)

Usage
1. npm install
2. npm start
3. POST /commit with JSON: { "repoOwner":"owner", "repoName":"repo", "path":"path/to/file.txt", "content":"file contents as string", "message":"Commit message", "branch":"branch-name" }

Security
- Never put private keys or secrets into chat or model prompts.
- Run this service on a secure host and store secrets in a secrets manager.

Notes
- The middleware does not send Claude input to GitHub directly; treat Claude output as untrusted and validate before committing.
- For human-in-the-loop workflows, set requireApproval and implement an approval UI.
