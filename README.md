<div align="center">

<img src="https://capsule-render.vercel.app/api?type=venom&color=gradient&customColorList=6,11,20&height=220&section=header&text=StandupBot&fontSize=72&fontColor=ffffff&fontAlignY=42&desc=Daily%20standups%2C%20without%20the%20meeting%20chaos&descAlignY=64&descSize=20" width="100%"/>

<br/>

<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=600&size=22&duration=2600&pause=900&color=4F46E5&center=true&vCenter=true&width=720&lines=Yesterday.+Today.+Blockers.+Done!;Team+standups+in+one+dashboard;Manager+reports+by+email" alt="Typing banner"/>

<br/>

<img src="https://img.shields.io/badge/ASP.NET%20Core-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core"/>
<img src="https://img.shields.io/badge/C%23-MVC-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#"/>
<img src="https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server"/>
<img src="https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white" alt="Bootstrap"/>

</div>

<img src="https://capsule-render.vercel.app/api?type=rect&color=gradient&customColorList=6,11,20&height=4" width="100%"/>

## 🤖 About

**StandupBot** is a daily standup management web app for teams. Team members submit their **Yesterday / Today / Blockers** updates, track their standup history, and managers get a searchable dashboard with date filters and one-click email reports.

| 📝 **Submit** | 📚 **History** | 👩‍💼 **Manager Dashboard** |
|:---:|:---:|:---:|
| Daily Yesterday · Today · Blockers update | View, edit and delete your past standups | Search by member, filter by date, send email report |

## ✨ Features

| | Feature | Details |
|:---:|---|---|
| 🔐 | **Authentication** | Register, login and logout with session-based access |
| 📝 | **Daily Standup Submission** | Yesterday's work, today's plan and blockers in one form |
| 📚 | **Standup History** | Members can view, edit and delete their own updates |
| 👩‍💼 | **Manager Dashboard** | All team standups in one place, with search by name and filter by date |
| 📧 | **Email Reports** | Send the standup report to the manager by email |
| 🗄️ | **EF Core + SQL Server** | Code-first database with migrations |

<img src="https://capsule-render.vercel.app/api?type=rect&color=gradient&customColorList=20,11,6&height=4" width="100%"/>

## 🔄 How It Works

```mermaid
flowchart LR
    A["🔐 Member Logs In"] --> B["📝 Submits Standup"]
    B --> C["🗄️ Saved to SQL Server"]
    C --> D["👩‍💼 Manager Dashboard"]
    D --> E["📧 Email Report"]
```

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| 🎨 **Frontend** | Razor Views · Bootstrap 5.3 · HTML · CSS · JavaScript |
| ⚙️ **Backend** | ASP.NET Core 8 MVC · C# |
| 🗄️ **Database** | SQL Server · Entity Framework Core 8 (code-first migrations) |
| 📧 **Email** | SMTP email service for manager reports |

## 📁 Project Structure

```text
standup-bot/
├── Controllers/     # Auth, Home, Standup, Manager
├── Models/          # User, Standup
├── Data/            # EF Core DbContext
├── Migrations/      # Database migrations
├── Services/        # Email service
├── Views/           # Razor pages (Auth, Standup, Manager, Home)
├── wwwroot/         # CSS and JavaScript
├── Program.cs
└── appsettings.json
```

<img src="https://capsule-render.vercel.app/api?type=rect&color=gradient&customColorList=11,6,20&height=4" width="100%"/>

## 🚀 Getting Started

**Prerequisites:** .NET 8 SDK and SQL Server (LocalDB or Express).

```bash
# 1. Clone the repository
git clone https://github.com/Subhashini-Anbalagan/standup-bot.git
cd standup-bot

# 2. Configure appsettings.json
#    - ConnectionStrings:DefaultConnection -> your SQL Server
#    - EmailSettings:FromEmail / AppPassword -> your Gmail + App Password

# 3. Create the database
dotnet ef database update

# 4. Run
dotnet run
```

> [!IMPORTANT]
> Never commit real email passwords or connection secrets. Keep them in local configuration or user secrets.

## 👩‍💻 Developer

<div align="center">

**A. Subhashini**

🎓 M.Sc. Information Technology · 💻 Java Full Stack Developer | AI & ML Enthusiast

<a href="https://github.com/Subhashini-Anbalagan"><img src="https://img.shields.io/badge/GitHub-Subhashini--Anbalagan-181717?style=for-the-badge&logo=github&logoColor=white" alt="GitHub"/></a>

<br/><br/>

⭐ If you found this project useful, consider giving it a **Star** on GitHub!

</div>

<img src="https://capsule-render.vercel.app/api?type=waving&color=gradient&customColorList=6,11,20&height=110&section=footer&text=Yesterday.+Today.+Blockers.+Done!&fontSize=22&fontColor=ffffff&fontAlignY=65" width="100%"/>
