# 4.0.0 compatibility and test scope

Target Windows 11 x64. Add-ons use version 1 data formats and the Creator CLI. A companion runs in a separate process with ConnectLab standing in for the host. The libraries and registration workflows are different.

- Checks on the extracted kit cover manifest validation, sample builds, CSV conversion and local integration.
- The local test covers offline use, both launch orders, refused actions and result queries. A successful test grants no access to production.
- Connect is absent from the Store edition. There is no public service for issuing production permits for custom AppIDs in the website edition.

[Integration guide](connect.md) · [Contents](../../README.md)
