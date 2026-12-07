# Compatibility with 2.1.0

This Creator Kit targets DesktopGadget 2.1.0 on Windows 11 x64. The add-on formats use schema version 1. See the reference for the sample's C# entry point and the Provider and Renderer formats.

- The packaged Creator SDK and CLI were built as version 2.1.0 using the distribution build configuration.
- The archive was extracted to a fresh directory and its files matched the bundled SHA-256 inventory. The CLI accepted the sample manifest and package and rejected an invalid ZIP.
- Hello, the Provider and Renderer pair, HTML output, resource values, and bundled assets passed with both the kit SDK and the public assemblies in a 2.1 RC1 management build. The CSV example and its four bundled tests passed.
- The DesktopGadget 2.1.0 management window has a **For creators** tab. Start by editing and previewing a drawing, then follow the guide to compile C#, sign, install, and run an add-on locally.
- **Screen recognition and magnification** is built into the 2.1 app. The Creator Kit covers add-on input, output, and display formats.

Screen text recognition can make mistakes. To correct how the app reads a word aloud, add the word and its pronunciation under **Read notifications aloud** → **Pronunciation dictionary**. Check important numbers, such as amounts, against the original screen.

The library checks used fixture data and ran without launching the app. The in-app compiler, HTML display, installation, and Marketplace submission and review require separate app acceptance checks.

[Getting started](getting-started.md) · [Data formats](reference.md) · [Contents](../../README.md)
