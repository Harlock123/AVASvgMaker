<!-- The start of every tagged release's notes (release.yml prepends it to GitHub's generated changelog). -->
## Install

One download per system, each a single program with everything inside (no .NET to install). The user guide is `AVASvgMaker-<version>-USERGUIDE.pdf`.

- **Windows** (`win-x64`, `win-arm64`): unzip and run `AVASvgMaker.exe`.
- **macOS** (`osx-arm64` for Apple silicon, `osx-x64` for Intel): untar and open `AVASvgMaker.app` (drag it to Applications if you like). It isn't signed with an Apple developer ID, so the first time macOS won't open it ("Apple could not verify AVASvgMaker is free of malware"): choose **Done**, then open **System Settings › Privacy & Security**, scroll down to the note about AVASvgMaker and click **Open Anyway** (and **Open Anyway** again, with your password). After that it opens like any other app. If macOS says instead that it "is damaged and can't be opened", it isn't: in Terminal, in the folder the app is in, clear the download mark once, then open it:
  ```bash
  xattr -dr com.apple.quarantine AVASvgMaker.app
  ```
- **Linux** (`linux-x64`, `linux-arm64`): untar and run `./AVASvgMaker`. To put it in the app launcher with its icon, run `./AVASvgMaker install-desktop` once.
