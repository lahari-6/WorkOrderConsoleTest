# Work Order Management System

A small full-stack .NET project built to practice C#, ASP.NET Web Forms, Web API, WCF, and SQL Server together in one real application.

## What it does

Manages the lifecycle of manufacturing work orders — from creation, through status updates, to a quality check and a final exportable report. It also manages the supporting data (Products and Machines) needed to create work orders in the first place.

## Tech Stack

- **C#** / .NET Framework
- **ASP.NET Web Forms** — UI
- **ASP.NET Web API** — REST API layer
- **WCF** — a service used as an alternate access point (practice for SOAP-style services)
- **SQL Server** — data storage, accessed via ADO.NET (no ORM)
- **XML / XSLT** — exporting and formatting a Work Order as a report

## Project Structure

| Project | Purpose |
|---|---|
| `WorkOrderApp.Core` | Models, Data Access Layer (DAL), and Business Logic |
| `WorkOrderApp.WebAPI` | REST API — one controller per entity, hosted on IIS |
| `WorkOrderApp.WebForms` | UI — Default.aspx, Dashboard.aspx, Report.aspx |
| `WorkOrderApp.WcfService` | WCF service exposing Work Order operations |

## Core Features

- Create / View Work Orders with pagination and status filtering
- Update Work Order Status with valid transition enforcement
- Create Products and Machines
- Quality Check — records Pass/Fail + defect notes
- Delete Work Orders
- Dashboard — summary counts per status
- XML Export + XSLT Report

## How to Run

1. Restore the SQL Server database on `LAHARI\SQLEXPRESS`, database name `WOMS_DB`
2. Open the solution in Visual Studio
3. Publish `WorkOrderApp.WebAPI` to IIS at `http://localhost/WorkOrderApi`
4. Run `WorkOrderApp.WebForms` via F5 or publish to IIS
5. Navigate to `Default.aspx` to use the app
6. Use `Dashboard.aspx` for summary stats and `Report.aspx` to generate XML/XSLT reports

## Known Issues / Lessons Learned

- **`[FromBody]` + route parameters**: only one parameter can be bound from the body in Web API — extra primitives need `[FromBody]` explicitly
- **IIS deployment is separate from Visual Studio**: changes aren't live until republished; sometimes the app pool needs recycling too
- **SQL Server identity columns have gaps**: failed inserts still increment the identity counter — gaps in IDs are expected and harmless
- **Shared UI feedback control**: one `Literal` for all status messages means the message shown reflects the last action taken, not necessarily the one currently being read
