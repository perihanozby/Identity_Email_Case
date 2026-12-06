
<div align="center">

# Postiva

### Internal Messaging & Mailbox Management System

A modern web application for secure communication, personalized message organization, and interactive mailbox analytics.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=flat-square)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?style=flat-square)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square)
![EF Core](https://img.shields.io/badge/Entity_Framework_Core-9.0-512BD4?style=flat-square)
![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?style=flat-square&logo=chartdotjs&logoColor=white)

</div>

## About the Project

**Postiva** is a full-stack internal messaging application developed as my second project within the .NET development training program organized by the Turkish Education Foundation (TEV) and M&Y Software Education Academy.

The project brings together secure authentication, internal communication, personalized mailbox management, and data visualization within a modern and responsive user interface.

Throughout the development process, I focused on building a maintainable application architecture, designing relational database structures, implementing secure account management, and creating a consistent user experience.

![Postiva Mailbox](screenshots/02-inbox.webp)

## Technologies & Architecture

The application is built with **ASP.NET Core MVC and .NET 9**, following a service-based architecture that separates application logic, data access, and presentation.

| Layer | Technologies |
| :--- | :--- |
| Backend | C#, .NET 9, ASP.NET Core MVC |
| Authentication | ASP.NET Core Identity |
| Database | Microsoft SQL Server |
| Data Access | Entity Framework Core, LINQ |
| Email Services | MailKit, MimeKit, SMTP |
| Frontend | Razor, HTML5, CSS3, Bootstrap, JavaScript |
| Data Visualization | Chart.js |

The project uses dependency injection, asynchronous programming, strongly typed ViewModels, ViewComponents, Partial Views, and the Entity Framework Core Code First approach.

```mermaid
flowchart LR
    A[Razor Views] --> B[MVC Controllers]
    B --> C[Service Layer]
    C --> D[Entity Framework Core]
    D --> E[(SQL Server)]
    B --> F[ASP.NET Core Identity]
    C --> G[SMTP Services]
```

## Authentication & Account Security

Postiva provides a complete authentication workflow powered by ASP.NET Core Identity.

Users can register, verify their email addresses, sign in with their username or email, and securely recover their passwords.

- Six-digit email verification with a five-minute expiration period
- HMAC-SHA256 protected verification codes
- Remember me and account lockout functionality
- Email-based password recovery
- Input validation and authorization controls

<p align="center">
    <img src="screenshots/01-login.webp" width="85%" alt="Postiva Sign In">
</p>

SMTP integration is used for email verification and password recovery, while communication between registered users is managed internally through the application database.

## Messaging & Mailbox Management

The messaging interface provides a three-panel layout that allows users to navigate their mailboxes, browse messages, and view message details without losing context.

Users can compose, reply to, forward, and organize messages through a unified interface.

<table>
    <tr>
        <td align="center">
            <img src="screenshots/03-compose.webp" width="100%" alt="Compose Message">
            <b>Compose Message</b>
        </td>
        <td align="center">
            <img src="screenshots/04-sent.webp" width="100%" alt="Sent Messages">
            <b>Sent Messages</b>
        </td>
    </tr>
    <tr>
        <td align="center">
            <img src="screenshots/05-starred.webp" width="100%" alt="Starred Messages">
            <b>Starred Messages</b>
        </td>
        <td align="center">
            <img src="screenshots/06-drafts.webp" width="100%" alt="Draft Management">
            <b>Draft Management</b>
        </td>
    </tr>
</table>

### Independent Message States

One of the key architectural decisions in Postiva is separating message content from individual user states.

Through the `MessageUserState` entity, each participant can independently manage read status, starred messages, and deletion states without affecting the other participant's mailbox.

The core database entities include:

`AppUser` · `Message` · `MessageUserState` · `Category` · `MessageCategory` · `EmailVerificationCode`

This structure provides a flexible foundation for personalized mailbox management.

## Categories, Search & Organization

Messages can be organized using multiple color-coded categories, allowing users to personalize their mailbox according to their needs.

![Work](https://img.shields.io/badge/Work-182F8D?style=flat-square)
![Personal](https://img.shields.io/badge/Personal-8EA0FD?style=flat-square)
![Important](https://img.shields.io/badge/Important-BA1A1A?style=flat-square)
![Education](https://img.shields.io/badge/Education-4357B4?style=flat-square)
![Finance](https://img.shields.io/badge/Finance-4B505B?style=flat-square)
![Other](https://img.shields.io/badge/Other-757683?style=flat-square)

![Category Management](screenshots/07-categories.webp)

The application also includes global search, multiple label assignments, and a trash management system with restoration and permanent mailbox removal.

<table>
    <tr>
        <td align="center">
            <img src="screenshots/08-label-management.webp" width="100%" alt="Label Management">
            <b>Multiple Label Assignments</b>
        </td>
        <td align="center">
            <img src="screenshots/09-search.webp" width="100%" alt="Global Search">
            <b>Global Search</b>
        </td>
    </tr>
    <tr>
        <td align="center">
            <img src="screenshots/10-trash.webp" width="100%" alt="Trash Management">
            <b>Trash & Restoration</b>
        </td>
        <td align="center">
            <img src="screenshots/14-categories-empty-detail.webp" width="100%" alt="Category Navigation">
            <b>Category Navigation</b>
        </td>
    </tr>
</table>

## Analytics Dashboard

The analytics dashboard provides a visual overview of the user's messaging activity through dynamic statistics and interactive Chart.js visualizations.

It includes mailbox statistics, seven-day messaging activity, read/unread distribution, and category-based insights generated from application data.

![Analytics Dashboard](screenshots/12-analytics.webp)

## Profile Management & User Experience

Users can update their personal information, manage their profile photos, and change their passwords through a dedicated account settings interface.

The application also includes custom error pages, reusable interface components, responsive layouts, and consistent visual feedback.

<table>
    <tr>
        <td align="center">
            <img src="screenshots/11-profile.webp" width="100%" alt="Account Settings">
            <b>Account Settings</b>
        </td>
        <td align="center">
            <img src="screenshots/13-error.webp" width="100%" alt="Custom Error Page">
            <b>Custom Error Handling</b>
        </td>
    </tr>
</table>

## Getting Started

### Requirements

- .NET 9 SDK
- Microsoft SQL Server
- Visual Studio or a compatible .NET development environment
- SMTP account for email verification and password recovery

### Installation

Clone the repository:

```bash
git clone https://github.com/perihanozby/Identity_Email_Case.git
cd Identity_Email_Case
dotnet restore
```

Configure the database connection string and SMTP settings according to your local environment.

Apply the database migrations using the Visual Studio Package Manager Console:

```powershell
Update-Database
```

Run the application:

```bash
dotnet run --project Identity_Email_Case
```

> Sensitive configuration values should be stored using .NET User Secrets or environment variables and should not be committed to version control.

## Development Experience

Developing Postiva allowed me to strengthen my practical understanding of authentication and authorization, relational database design, service-based architecture, asynchronous programming, and full-stack web development.

The project's core workflows were manually tested throughout development, with particular attention to account security, message state isolation, data consistency, and user experience.

## Author

**Perihan Özbay**  
Software Engineer

[![GitHub](https://img.shields.io/badge/GitHub-perihanozby-181717?style=flat-square&logo=github)](https://github.com/perihanozby)

Developed as part of the .NET development training program by **TEV & M&Y Software Education Academy — 2026**.

---

<div align="center">

**Postiva — Secure communication. Personalized organization.**

</div>
