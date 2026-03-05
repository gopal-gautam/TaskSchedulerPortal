# Task Scheduler Portal

A lightweight internal web portal for managing and running Windows Task Scheduler jobs.

The portal provides a clean dashboard where administrators can:

- Discover all Windows scheduled tasks
- Publish selected tasks for users to trigger
- Monitor task execution status
- Apply cooldown rules to prevent abuse
- View recent run history
- Control access via admin login

The application is designed for internal operations tooling, similar to a mini Jenkins-style dashboard for Windows scheduled tasks.

---

# Features

## Windows Task Discovery

The admin dashboard reads all tasks from Windows Task Scheduler and displays:

- Task Name
- Task Path (for example \Company\Orders\Dropship)
- Status (Running / Idle)
- Last Run Time
- Duration
- Last Result code
- Cooldown timer (if published)

Tasks can be published or unpublished directly from this view.

---

## Task Publishing

Publishing a task makes it available to users through the web portal.

When published, the system stores configuration in LiteDB including:

- Task path
- Display name
- Cooldown duration
- Enabled status
- Success return code

Published tasks appear on the main portal page where users can trigger them.

---

## Cooldown Protection

Cooldown prevents tasks from being triggered repeatedly.

Example:

Cooldown: 300 seconds

After a user runs a task, the portal will block additional runs until the cooldown period expires.

The admin dashboard shows the remaining cooldown timer.

---

## Admin Authentication

The admin section is protected by cookie authentication.

Admins must log in at:

/admin/login

Once authenticated they can access:

/admin/tasks  
/admin/published-tasks

The navigation bar automatically shows Logout when an admin session is active.

---

# CLI Admin Management

Admins are created through the command line tool.

This avoids insecure default passwords.

Create an admin:

dotnet run -- create-admin <username> <password>

Example:

dotnet run -- create-admin michael StrongPassword123

If the username already exists the command will exit safely.

Future CLI commands can include:

create-admin  
list-admins  
delete-admin  
reset-password  

---

# Task Folder Filtering

Most Windows systems contain hundreds of system tasks.

To avoid clutter, the portal only shows tasks from specific folders defined in configuration.

Example configuration:

{
  "TaskScheduler": {
    "AllowedFolders": [
      "\\Company",
      "\\Custom"
    ]
  }
}

Only tasks whose path begins with those folders will appear in /admin/tasks.

Examples that will be visible:

\Company\Orders\DropshipOrders  
\Company\Sync\Amazon  
\Custom\NightlyImport  

Examples that will be hidden:

\Microsoft\Windows\DiskCleanup  
\Microsoft\Windows\UpdateOrchestrator  

---

# Architecture

Windows Task Scheduler  
        ↓  
TaskDiscoveryService  
        ↓  
Admin Dashboard  
        ↓  
Publish / Unpublish  
        ↓  
LiteDB Storage  
        ↓  
User Task Portal  

---

# Technology Stack

- ASP.NET Core MVC
- LiteDB (embedded database)
- Windows Task Scheduler API
- Cookie Authentication
- Razor Views

This stack keeps the system lightweight and easy to deploy.

---

# Project Structure

TaskSchedulerPortal
│
├── Config
│   TaskSchedulerOptions.cs
│
├── Domain
│   PublishedTask.cs
│   TaskRun.cs
│   WindowsTaskInfo.cs
│   AdminUser.cs
│
├── Data
│   LiteDbContext.cs
│   Repositories
│
├── Services
│   TaskDiscoveryService.cs
│   ExecutionService.cs
│   CooldownService.cs
│   PasswordService.cs
│
├── Controllers
│   AdminTasksController.cs
│   AdminAuthController.cs
│
├── Views
│
└── Program.cs

---

# Database

The system uses LiteDB, a lightweight embedded NoSQL database.

The database file is stored locally:

App_Data/taskportal.db

Collections:

published_tasks  
task_runs  
admin_users  

---

# Running the Application

Restore dependencies:

dotnet restore

Run the application:

dotnet run

Open the portal:

http://localhost:5000

Admin login:

http://localhost:5000/admin/login

---

# Deploying to Windows Server / IIS

1. Publish the application

dotnet publish -c Release

2. Deploy the published files to IIS

3. Ensure the application pool identity has permission to:

- Read Windows Task Scheduler tasks
- Execute tasks

4. Ensure the App_Data folder is writable.

---

# Example Admin Dashboard

Task Name        Path                         Status   Last Run   Result   Cooldown
-----------------------------------------------------------------------------------
DropshipOrders   \Company\Orders\Dropship     Running  10:01      0        2m
AmazonSync       \Company\Sync\Amazon         Idle     09:58      0        -
RebuildSearch    \Company\Search\Rebuild      Idle     09:55      1        -

Buttons allow:

Publish  
Unpublish  

---

# Security Notes

- Admin users stored in LiteDB
- Passwords hashed
- Cookie authentication
- Admin area protected via [Authorize]
- No default admin accounts

---

# Future Enhancements

Potential upgrades include:

Live Task Dashboard  
Auto-refresh showing running tasks in real time.

Task History Timeline  
Display recent execution history for each task.

Example:

DropshipOrders  
10:01 SUCCESS  
09:55 SUCCESS  
09:50 FAILED  

Folder Grouping  
Display tasks grouped by scheduler folder for easier navigation.

Task Dependency Chains  
Allow triggering workflows such as:

Import Orders  
   ↓  
Process Orders  
   ↓  
Generate Labels  
   ↓  
Send Tracking  

---

# License

Internal operations tool for managing Windows automation tasks.