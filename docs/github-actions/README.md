# GitHub Actions references

These workflows are inactive examples. They are packaged with the template and generated
under `docs/github-actions`, outside GitHub's `.github/workflows` discovery directory.
No deployment destination or credential is configured by generating an app.

The framework repository already runs persistence tests and package/generation/build checks
in its `.github/workflows/validate.yml` workflow.
Keep using that CI for framework changes. The examples below are for a generated application's
web release; they do not build the MAUI clients or replace application-specific tests.

## Publish a static web artifact

1. In the generated app's repository, copy [publish-web.yml](publish-web.yml) to
   `.github/workflows/publish-web.yml` and commit it to the default branch so manual dispatch is available.
   The generated copy already uses your project name.
   Review the project path if you later rename or move the web project.
   A root `global.json` is preserved and its SDK is installed by `setup-dotnet`; keep that
   pin compatible with .NET 10. Without one, the workflow selects the installed .NET 10 SDK
   in a temporary `global.json` in the runner checkout.
2. Run **Publish web reference** manually on a reviewed commit. Set `path_base` to `/` for
   root hosting or a path such as `/my-app/` for a subdirectory. The example accepts only
   slash-delimited letters, digits, underscores, and hyphens.
3. Download the `web-site` artifact from that run. It contains the **complete** web project's
   publish output: `web.config` at the root and static assets under `wwwroot`, including any
   `.well-known` files. The artifact expires after 14 days. Retain the run URL and commit SHA
   for release review.

The source `index.html` base path is changed before `dotnet publish`, keeping the PWA's
generated asset hashes consistent. Do not edit `index.html` after publishing. Only the
web publish directory is uploaded, with hidden files enabled to retain static-site metadata;
keep credentials and private configuration out of that directory.

This workflow has no deployment step. For a general static host, serve the contents of
`wwwroot`; for IIS, deploy the entire artifact so `web.config` can route into `wwwroot`.
Use a host supporting Blazor routing, MIME types, and HTTPS. Use the published service worker, verify caching,
and smoke-test navigation and offline startup at the intended base path.

## Optional IIS subdirectory deployment

[deploy-iis.yml](deploy-iis.yml) retains the IIS subapplication example. Enable it only after
choosing and reviewing your own destination:

1. Provision an existing IIS site and a single-subdirectory application (for example `my-app`)
   with a dedicated physical directory for this static app. Follow the [Blazor IIS hosting guidance](https://learn.microsoft.com/en-us/aspnet/core/blazor/host-and-deploy/webassembly/iis?view=aspnetcore-10.0).
   Configure static content, the URL Rewrite module, the published `web.config`, and an
   application pool with **No Managed Code**.
   Configure HTTPS and directory permissions. This workflow does not create sites, app pools,
   bindings, DNS records, or cloud resources. Check inherited parent-site handlers when
   hosting a standalone Blazor app as a subapplication.
2. Configure a trusted, dedicated Windows self-hosted runner on the IIS host with PowerShell 7,
   the Windows PowerShell `WebAdministration` module, and permission to read IIS configuration
   and write that app directory. Give it a unique label. Keep untrusted PR workflows off this
   runner; [self-hosted runners require careful access control](https://docs.github.com/en/actions/concepts/security/compromised-runners).
   Keep its Actions runner current for the artifact action's runtime requirements.
3. Create a [protected GitHub environment](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments)
   with required reviewers and allowed deployment branches appropriate to your repository.
   Set its environment variables `IIS_SITE` (existing site name) and `IIS_APPLICATION`
   (application name without slashes). Use an environment your account/plan can protect.
   Review workflow changes as privileged code. No custom secret is needed: the workflow uses
   the scoped `GITHUB_TOKEN` to read artifacts from the same repository and the runner's local
   identity to copy files.
4. Copy the example to `.github/workflows/deploy-iis.yml` on the generated repo's default branch.
   First publish with `path_base` equal to `/<IIS_APPLICATION>/`. Review the artifact and its
   commit, then manually dispatch **Deploy IIS reference** with the exact successful publish
   run ID (the number in `/actions/runs/<id>`), protected environment, and runner label.
   Check `confirm_deployment` and have the environment reviewer verify that selection.

Deployment downloads `web-site` from that exact successful manual publish run rather than
selecting the latest build. It verifies the base path and copies into the existing application's
physical directory. It overwrites matching files and retains extra destination files; review
cleanup separately. Back up the directory first. File copying is not atomic and may briefly
serve mixed versions, so plan a maintenance window and verify the deployed PWA. Neither workflow
runs automatically on pushes, PRs, or successful builds.

## Validation boundaries

The framework CI builds a generated app and checks the packaged template; it does not execute
these reference workflows. Validate the YAML with `actionlint` after adapting it. A successful
web publish verifies artifact creation, not IIS setup, browser persistence, or offline behavior.
IIS deployment requires the operator's configured host and a separate deployment smoke test.

See the official [upload-artifact](https://github.com/actions/upload-artifact) and
[download-artifact](https://github.com/actions/download-artifact) references for artifact inputs,
retention, and supported runner versions.
