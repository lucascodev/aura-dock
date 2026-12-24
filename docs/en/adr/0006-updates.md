# 0006. Updates from GitHub, only when asked

Date: 2026-12-23. Status: accepted.

## Context

Whoever installs a version needs to know about the next ones, above all when it corrects a security problem. The app promised not to use the internet by itself, and an updater downloads and runs a program, which is what an attacker would like to control.

## Decision

1. The search happens when the person clicks **Procurar**, or once a day if they turn on the notice, which starts off.
2. The app asks GitHub for the newest published release. The request has no data of the person or of the computer.
3. Only an installer in the releases of this repository, over HTTPS, is accepted.
4. The file must have the size and the SHA-256 that GitHub informs. It stays open from the check until the installer starts, so that it cannot be replaced.
5. Nothing is installed without a confirmation. The installer closes the dock and opens it again.
6. A copy from the zip only opens the page of the download, because there is no installation to replace.

## Alternatives

- **Notice turned on from the start**: more people would update, but the app would use the internet without anyone asking.
- **Silent update**: closes the terminal and the windows of the app without warning.
- **Only winget**: safe and free, but most people do not know it, and each version takes time to be accepted there.
- **An update library**: does more, but would be the first package of others in the app.

## Consequences

- Who does not turn on the notice needs to remember to search.
- The hash proves that the file arrived whole, not who made it. Who controlled the GitHub account could publish a false version. The digital signature, still pending, reduces this.
- The name of the installer and `/REOPEN=1` are now a contract with the versions already installed. Changing them breaks the update of who has an old one.
