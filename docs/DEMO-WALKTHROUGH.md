# PeopleHub (HRM) — Demo walkthrough

Local URLs: **UI** http://localhost:5401 · **API/Swagger** http://localhost:5400/swagger

Screenshots live in [`docs/demo/`](demo/). Deck: [`PeopleHub-HRM-Demo.pptx`](PeopleHub-HRM-Demo.pptx)

### Seeded accounts

| Role | Email | Password |
|------|-------|----------|
| Admin | `admin@hrm.local` | `Admin123!` |
| HR | `hr@hrm.local` | `Hr123456!` |
| Employee | `jane.doe@hrm.local` | `Employee1!` |
| Employee | `john.smith@hrm.local` | `Employee1!` |

---

## 1. Landing

PeopleHub ESS pitch: leave, WFH, announcements, holidays, JWT roles.

![Home](demo/06-home.png)

## 2. Sign in (all roles)

Demo chips fill Admin / HR / Employee credentials.

![Login](demo/07-login.png)

## 3. Employee — ESS dashboard

Balances (Annual, Sick, Personal, WFH), company announcements, upcoming holidays.

![Employee dashboard](demo/01-employee-dashboard.png)

## 4. Employee — Leave & WFH

Apply Annual / Sick / Personal / WFH; track own requests only (no approve/reject).

![Employee leaves](demo/02-employee-leaves.png)

## 5. Employee — Announcements feed

Read-only company feed (pinned / important / urgent / info).

![Employee announcements](demo/03-employee-announcements.png)

## 6. Holiday calendar

General + restricted holidays for the year.

![Holidays](demo/04-holidays.png)

## 7. Employee — Profile

Linked employee record required for leave apply.

![Profile](demo/05-employee-profile.png)

## 8. HR Manager — Dashboard

Approvals queue count, org stats, post-announcement shortcuts, Departments nav.

![HR dashboard](demo/08-hr-dashboard.png)

## 9. HR Manager — Leave approvals

See everyone’s leave; Approve / Reject pending WFH and leave (Admin/HR only).

![HR leave approvals](demo/09-hr-leave-approvals.png)

## 10. HR Manager — Announcements CRUD

Publish, pin, set priority, edit, delete. Employees only see the live feed.

![HR announcements](demo/10-hr-announcements.png)

## 11. HR / Admin — Departments

Create and edit org units.

![Departments](demo/11-hr-departments.png)

## 12. Admin — Dashboard

Same HR desk tools with Admin role badge and full control.

![Admin dashboard](demo/12-admin-dashboard.png)

## 13. Admin — Employee directory

Search + create/edit employees (Admin/HR).

![Employees](demo/13-admin-employees.png)

## 14. API (Swagger)

JWT-secured Auth, Announcements, Leaves (mine/balances/pending/review), Holidays, Employees, Departments.

![Swagger](demo/14-swagger.png)

---

### Demo script (spoken)

1. Home → Sign in → use **Employee** chip → show ESS dashboard (balances + feed + holidays).
2. Leave → apply **WFH** → show “My leave requests” only (no company queue).
3. Announcements → read-only feed → Holidays calendar → Profile.
4. Sign out → **HR** chip → dashboard Approvals card → Leave pending Approve/Reject → Announcements Publish/Edit.
5. Departments → edit org structure.
6. Sign out → **Admin** chip → Employees create/edit → Swagger Authorize with JWT.
