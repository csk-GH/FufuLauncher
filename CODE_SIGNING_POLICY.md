# Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

## Project

FufuLauncher（Silent Orbit maintenance fork），a Windows desktop launcher and plugin manager for Genshin Impact.
Source repository: https://github.com/csk-GH/FufuLauncher

## Team roles and members

- Author (committer): Silent Orbit (GitHub [@csk-GH](https://github.com/csk-GH))
- Reviewer: Silent Orbit (GitHub [@csk-GH](https://github.com/csk-GH))
- Approver: Silent Orbit (GitHub [@csk-GH](https://github.com/csk-GH))

At present this is a one-maintainer project. All releases are built from this public repository and every
signing request is reviewed and approved manually before it is submitted to SignPath.

## Privacy policy

https://csk-gh.github.io/FufuLauncher/PrivacyPolicy.html

The launcher's telemetry is disabled by default and starts only after the user explicitly enables and confirms
"使用遥测" in the settings. The privacy policy describes what is sent to Sentry, the local cache/retention,
and how to withdraw consent or request deletion.

## Release signing process

1. The release build is produced by the GitHub Actions workflow in `.github/workflows/build-release.yml` from
   source in this repository (no local or unverified builds are submitted).
2. The unsigned installer is uploaded as a workflow artifact and submitted to SignPath for signing.
3. The approver above reviews the release and approves the signing request.
4. The signed installer is downloaded and attached to the GitHub Release.
