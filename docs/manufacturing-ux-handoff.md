# Mabati manufacturing UX handoff

## Delivery status and priorities

The dashboard uses the supplied Amdash template's sidebar, topbar, cards and Highcharts assets. Its values are hard-coded samples, not production telemetry; notifications and messaging are not connected. The Admin area already has routes for orders, coils, items, vendors and customers. Application endpoints require authentication by default, while Identity's anonymous entry and recovery pages and static assets remain accessible. This is not role-based authorization: module and plant permissions still need implementation. Account entry and recovery pages use the Amdash authentication shell; their form content and handlers remain the Identity defaults. Account management and MVC views use the Amdash shared shell. The workflows have not been verified end to end; SSO and email delivery are not configured, and the privacy page still needs approved legal content. Confirm the bundled Highcharts license before production use.

This document is a design and engineering handoff, not a Figma file. No Figma document or provider integration has been created. The screen specifications below are ready to translate into Figma frames; confirm the plant's workflows, role model, legal copy, SSO provider and business definitions before implementation.

| Priority | Deliverable | Dependency / outcome |
| --- | --- | --- |
| P0 | Identity security, role enforcement, shared shell and real operational dashboard | Establish tenant/plant boundaries, permissions, telemetry and KPI definitions. |
| P1 | Planning, shop floor, quality, inventory and dispatch | Close the coil-to-order traceability loop. |
| P2 | Maintenance, procurement, recipes and alerts | Improve asset availability and material continuity. |
| P3 | HR, analytics, onboarding and brand administration | Extend governance and reporting after operational data is reliable. |

## Screen set for Figma

Create desktop frames at 1440 x 1024 and mobile frames at 390 x 844, with a 12-column desktop grid, 24 px gutters and 32 px outer margins; use 16 px mobile margins. Use auto-layout and components with default, hover, focus, disabled, loading, error and empty variants. Include keyboard focus and validation annotations. Auth screens use the template's `authentication-*` layouts; authenticated screens use the sidebar, topbar and content region from `index.html`. The dashboard implementation is the reference for desktop and responsive layout, not a Figma export.

| Frame | Layout and primary controls | Required states / behavior |
| --- | --- | --- |
| Login | Brand, email, password, show password, sign in, forgot password, SSO link. | Invalid credentials, lockout, loading, accessible validation; do not reveal whether an account exists. |
| SSO | Organization/domain input and continue; return to login. | Redirect, provider unavailable, unknown organization; use configured OIDC provider and validated return URL. |
| MFA | Code entry, verify, recovery code and resend where supported. | Invalid/expired code, rate limit, recovery, accessible error; do not expose secrets. |
| Forgot password | Email, send reset link, back to login. | Always show a neutral confirmation; expired link and resend. |
| User registration | Name, work email, password and confirmation; submit and sign-in link. | Invitation or approved registration policy, password guidance, duplicate-email-neutral feedback, email confirmation. |
| User profile | Account tabs for contact details, password, MFA and sessions. | Save confirmation, field errors, reauthentication for sensitive changes. |
| Company profile | Organization details, plant, timezone and units; save. | Admin-only edit, validation, unsaved changes and read-only state. |
| Roles & permissions | Role list, permission matrix grouped by module, add/edit role. | Explicit allow/read/write/approve choices, protected system roles, confirmation and audited changes. |
| Brand guidelines | Logo preview, color swatches, typography, spacing and reusable component examples. | Token names, accessible contrast, do not allow unvalidated brand colors. |
| Onboarding tour | Dismissible contextual steps anchored to navigation and key actions. | Skip, back, next, finish; persist per user, keyboard accessible, respect reduced motion. |
| Privacy / terms | Readable legal content, version and effective date; acceptance only where required. | Approved legal copy, version history and consent audit when applicable. |
| Dashboard | Sidebar/topbar, shift strip, ten KPI cards, line table and attention list. | Loading, empty, stale, disconnected and restricted states; keyboard-operable card details. |

Use the supplied `authentication-signin.html`, `authentication-signup.html`, `authentication-forgot-password.html`, `authentication-reset-password.html`, `user-profile.html`, `form-elements.html`, `table-datatable.html` and `component-modals.html` as visual references. Do not copy their demo copy or assume their forms implement security. The existing Identity UI must be scaffolded or customized for the proposed designs; SSO, company administration, role management and onboarding need separate implementation.

## Module mapping

The region names refer to the template shell: sidebar for navigation, topbar for plant/shift context, content header for filters and actions, main content for list or work surface, and side panel/modal for details or confirmation. Link to existing routes only where the corresponding controller already exists; the rest are planned.

| Module | Template region | Components | Data widgets / actions |
| --- | --- | --- | --- |
| Production Planning | Sidebar > Production; content header and main grid | Calendar, filter bar, schedule table, job modal | Planned vs actual, capacity by line, due jobs; schedule/resequence. |
| Shop Floor Control | Sidebar > Production; main work queue | Job cards, progress bars, status chips, confirmation modal | WIP, output per job, downtime; start/pause/complete with reason. |
| Machine Monitoring (IIoT) | Sidebar > Machines; content grid and detail panel | Status tiles, trend chart, event table | Machine state, speed, temperature, last-seen and downtime; inspect events. |
| Quality Control & Inspections | Sidebar > Quality; list and detail panel | Checklist form, exception table, photo attachment, status chip | Pass/fail, defects by type, pending disposition; record/hold/release. |
| Inventory & Warehouse | Sidebar > Inventory; table and location panel | Search, filter, stock table, transaction form | On-hand, reserved, available, low stock and aging; transfer/adjust. Existing Items and Coils routes are starting points. |
| Raw Material Intake | Sidebar > Inventory; intake form and lot table | Form, barcode field, attachment, confirmation modal | Received weight, supplier lots, inspection hold; receive and label coil. |
| BOM & Recipes | Sidebar > Production; master/detail | Versioned form, component table, approval dialog | Material per sheet, yield, revision status; draft/approve. |
| Maintenance Scheduling | Sidebar > Maintenance; calendar and work queue | Calendar, work-order table, checklist | Overdue tasks, downtime, next service; assign/complete. |
| Procurement & Suppliers | Sidebar > Procurement; supplier and purchase-order lists | Supplier table, PO form, status chips | Open POs, lead time, overdue deliveries; create/approve PO. Existing Vendors route is a starting point. |
| Sales Orders & Dispatch | Sidebar > Orders; list and order detail | Table, fulfillment progress, dispatch form | Pending orders, due today, dispatch readiness; allocate/dispatch. Existing Orders route is a starting point. |
| HR & Shift Rosters | Sidebar > People; roster grid | Calendar, assignment form, availability chips | Coverage, absences, overtime; assign shifts. Restrict personal information. |
| Analytics & Reports | Sidebar > Reports; filter header and charts | Date/plant filters, charts, export menu, tables | Output, OEE, scrap and utilization trends; export authorized data. |
| Alerts & Audit Trail | Sidebar > Alerts; queue and event detail | Severity chips, filterable table, detail drawer | Open/acknowledged alerts, audit events, last updated; acknowledge with audit. |

## Component inventory and KPI drilldowns

Use the supplied Amdash styles, icons, buttons, responsive tables, forms, cards and modals; adapt `component-buttons.html`, `component-cards.html`, `component-badges.html`, `form-elements.html`, `table-datatable.html` and `charts-apex-chart.html`. Promote the dashboard's metric card into a typed Razor partial or view component once data is wired. Inputs: label, value, unit, comparison, status text/tone, time series, detail URL, freshness and authorization. Cards must not communicate status by color alone. Chart alternatives must expose values in text or a table. Use the template's existing palette, Roboto typography and spacing; validate contrast for each actual foreground/background pair.

| KPI | Definition to confirm | Drilldown / contextual action |
| --- | --- | --- |
| Production rate | Good sheets produced / productive hour, scoped to shift and line. | Hourly trend and job breakdown; open line. |
| Throughput | Good sheets completed in selected interval. | Output by line/job; open production queue. |
| OEE | Availability x performance x quality; agree planned time, ideal rate and good-count definitions. | Three factors, downtime reasons and line trend. |
| Scrap rate | Scrap weight / input weight x 100, with units and time scope shown. | Defects and coil lots; open quality exceptions. |
| Machine utilization | Running time / scheduled time x 100, excluding agreed exclusions. | Machine state timeline and downtime; open machine. |
| Work-in-progress | Count of released jobs not completed or cancelled. | Queue by line, age and due date; open job. |
| Inventory levels | Available = on-hand minus reserved, grouped by material and unit. | Coil lot, location and low stock; open inventory. |
| Pending orders | Orders not fully dispatched, excluding cancelled orders. | Due date, allocation and customer; open order. |
| QC failures | Failed checks in interval, with unresolved count separately. | Failure reason and disposition; open inspection. |
| Maintenance alerts | Open maintenance alerts by severity. | Affected asset and work order; open maintenance queue. |

For all ratios show `--` and an explanatory empty state when denominator is zero. Show time window, target source and last update; distinguish missing, stale and zero data. Drilldowns and actions above are proposed; the sample cards currently expand to show a short detail only.

## Integration and access contract (proposed)

These are recommended contracts, not implemented endpoints. Require authenticated, server-side authorization scoped to organization and plant for every read, command and stream subscription. Do not rely on hidden navigation. Suggested roles: operator (own line read and job events), supervisor (planning and approval), quality (inspection/disposition), maintenance (work orders), warehouse (stock transactions), sales (orders/dispatch), analyst (read/export), administrator (identity/settings). Treat separation-of-duties and cross-plant access as explicit policy decisions; audit privileged actions and changes. Existing controllers must be reviewed and protected before production use.

| Method / endpoint | Purpose |
| --- | --- |
| `GET /api/v1/dashboard?plantId={id}&shiftId={id}` | KPI snapshot, status and freshness. |
| `GET /api/v1/production/jobs?plantId={id}&status={status}` | Paged work queue and plan. |
| `POST /api/v1/production/jobs/{id}/events` | Authorized start, pause or completion event; idempotency key and reason where required. |
| `GET /api/v1/machines?plantId={id}` | Machine list, current state and last observation. |
| `GET /api/v1/machines/{id}/metrics?from={utc}&to={utc}` | Historical, downsampled readings. |
| `GET /api/v1/quality/inspections`, `POST /api/v1/quality/inspections` | Inspections and results with lot/job traceability. |
| `GET /api/v1/inventory/coils`, `POST /api/v1/inventory/receipts` | Stock and auditable material intake. |
| `GET /api/v1/orders`, `GET /api/v1/maintenance/work-orders`, `GET /api/v1/alerts` | Filtered, paginated operational queues. |
| `GET /api/v1/audit-events` | Privileged, paginated, immutable audit view. |
| `WS /api/v1/stream?plantId={id}` | Authorized machine/alert events after an initial REST snapshot. |

IIoT flow: machine/PLC -> authenticated edge gateway -> ingestion service/broker -> normalized timestamped events -> storage and aggregation -> REST snapshot plus WebSocket fan-out. Never connect browsers directly to PLCs. Use TLS, device identity, per-plant authorization, UTC timestamps, monotonic sequence per stream, deduplication and bounded retention. On reconnect, request a fresh snapshot or replay from the last sequence; handle gaps, duplicates, out-of-order events and heartbeat timeout. Throttle UI updates and downsample history. Display last-observed time and a stale/disconnected indicator instead of continuing to label old values live. No operational control commands through the metrics stream.

REST responses should include correlation ID, pagination metadata where applicable, and RFC 7807 problem details for errors. Commands use CSRF protection when cookie-authenticated, validation, concurrency tokens and idempotency where appropriate. Handle 401 with sign-in, 403 with a permission state, 409 with a refresh/reconcile flow, 429 with backoff and 5xx/network errors with retry. Show skeletons on initial load, retain last known data with timestamp when refresh fails, and provide actionable empty states. Avoid storing credentials or sensitive personal data in browser storage or logs. See [sample-contracts.json](sample-contracts.json) for example payloads.

## QA checklist

- [ ] Desktop, tablet and 320/390 px mobile: no clipped labels, accidental page overflow or overlapping content; wide tables scroll locally.
- [ ] Keyboard-only navigation, visible focus, skip link, logical heading order, accessible names, modal focus return and Escape behavior.
- [ ] Screen reader announces form errors, status and loading changes; chart data has a text alternative; color is never the sole indicator.
- [ ] Validate WCAG 2.2 AA contrast, zoom to 200% and 400%, touch targets and reduced motion with automated and manual checks.
- [ ] Test login, reset, registration, SSO and MFA failure, lockout, recovery, session expiry and approved redirect paths.
- [ ] Verify server-side role and plant isolation for every route, API, export and WebSocket subscription; test forbidden direct requests.
- [ ] Test no data, zero denominators, delayed/out-of-order/duplicate telemetry, disconnect/reconnect, stale data and clock/timezone changes.
- [ ] Check KPI formulas against approved shift and line fixtures, units, thresholds and coil-to-order traceability.
- [ ] Test validation, concurrency conflicts, idempotent retries, audit events and error recovery for write actions.
- [ ] Validate approved privacy/terms copy, consent/version rules, translations and responsive identity frames.

## Estimated effort

Indicative person-days, excluding procurement of devices, provider licensing, infrastructure, legal approval and existing data remediation. Parallel delivery is possible; validate estimates after discovery.

| Work | Person-days |
| --- | ---: |
| Discovery, KPI definitions and plant workflow validation | 5-8 |
| Figma component library, dashboard and identity screen set | 10-15 |
| Identity customization, SSO/MFA and authorization | 15-25 |
| Dashboard APIs, aggregation, streaming and integration | 20-30 |
| Priority production, quality, inventory and order workflows | 35-55 |
| Remaining modules and reports | 45-75 |
| Accessibility, security, integration and user acceptance testing | 15-25 |
| **Total** | **145-233** |

Estimates assume existing master data and stable interfaces; IIoT gateway procurement and plant-specific integrations can materially change the range.