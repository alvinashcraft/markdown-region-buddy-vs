# Quality of life: next release after 2.0.0

## Pending

- [ ] Add search to **Focus on Section**. Filter by type or name without losing selections when the filter changes.
- [ ] Accept a focus selection by double-clicking a result. Keep keyboard and multi-select behavior intact.
- [ ] Make the hover preview line limit configurable under **Tools > Options > Markdown Region Buddy**. Keep 20 lines as the default and test truncation at the limit.
- [ ] Investigate loading the package only when Markdown features are needed. Verify command availability, persisted decorations and standalone files opened without a solution.
- [ ] Investigate why the Marketplace **Works with** section lists both VS 2026 and VS 2022. Check whether it combines compatibility across published packages. Clarify that 2.x requires VS 2026 or later and VS 2022 users need 1.0.0.

## Covered in 2.0.0

The shared snapshot cache and regression tests for tab boundaries, code fences and nested regions were brought forward with the correctness and performance fixes.