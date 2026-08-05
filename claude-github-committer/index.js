require('dotenv').config();
const express = require('express');
const bodyParser = require('body-parser');
const { Octokit } = require('@octokit/rest');
const { createAppAuth } = require('@octokit/auth-app');

const app = express();
app.use(bodyParser.json({ limit: '1mb' }));

const APP_ID = process.env.GITHUB_APP_ID;
const PRIVATE_KEY = process.env.GITHUB_PRIVATE_KEY && process.env.GITHUB_PRIVATE_KEY.replace(/\\n/g, '\n');
const INSTALLATION_ID = process.env.GITHUB_INSTALLATION_ID; // optional

if (!APP_ID || !PRIVATE_KEY) {
  console.error('GITHUB_APP_ID and GITHUB_PRIVATE_KEY are required in env');
  process.exit(1);
}

async function getInstallationAuth() {
  const auth = createAppAuth({
    appId: APP_ID,
    privateKey: PRIVATE_KEY,
    installationId: INSTALLATION_ID ? Number(INSTALLATION_ID) : undefined,
  });
  const installationAuth = await auth({ type: 'installation' });
  return installationAuth.token;
}

app.post('/commit', async (req, res) => {
  try {
    const { repoOwner, repoName, path, content, message, branch } = req.body;
    if (!repoOwner || !repoName || !path || !content || !message) {
      return res.status(400).json({ error: 'Missing required fields: repoOwner, repoName, path, content, message' });
    }

    const token = await getInstallationAuth();
    const octokit = new Octokit({ auth: token });
    const branchRef = branch || 'main';

    // Try to get existing file to obtain sha
    let sha;
    try {
      const resp = await octokit.repos.getContent({ owner: repoOwner, repo: repoName, path, ref: branchRef });
      if (Array.isArray(resp.data)) {
        // path is a dir
        sha = undefined;
      } else {
        sha = resp.data.sha;
      }
    } catch (e) {
      // file doesn't exist
      sha = undefined;
    }

    const encoded = Buffer.from(content, 'utf8').toString('base64');
    await octokit.repos.createOrUpdateFileContents({
      owner: repoOwner,
      repo: repoName,
      path,
      message,
      content: encoded,
      branch: branchRef,
      sha,
    });

    return res.json({ ok: true });
  } catch (err) {
    console.error(err);
    return res.status(500).json({ error: err.message });
  }
});

const port = process.env.PORT || 3000;
app.listen(port, () => console.log(`claude-github-committer listening on ${port}`));
