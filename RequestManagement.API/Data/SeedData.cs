using RequestManagement.API.Entities;
using RequestManagement.API.Enums;

namespace RequestManagement.API.Data;

public static class SeedData
{
    public static Request[] GetRequests() =>
    [
        // ── High Priority ─────────────────────────────────────────────────────
        new Request
        {
            Id = 1, Title = "New Laptop Request",
            Description = "My current computer is experiencing serious performance issues. I am requesting a new laptop with at least 32GB RAM and an i7 processor for software development.",
            RequesterName = "John Smith", Priority = Priority.High, Status = RequestStatus.Open,
            CreatedAt = new DateTime(2025, 12, 1, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2025, 12, 1, 9, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 2, Title = "Server Access Permission",
            Description = "I do not have SSH access to the production server. I am urgently requesting access permission for DevOps processes.",
            RequesterName = "Michael Johnson", Priority = Priority.High, Status = RequestStatus.InProgress,
            CreatedAt = new DateTime(2025, 12, 20, 10, 30, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2025, 12, 22, 14, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 3, Title = "Adobe Creative Suite License",
            Description = "An Adobe Photoshop and Illustrator license is needed for marketing materials. The current license has expired.",
            RequesterName = "Emily Davis", Priority = Priority.High, Status = RequestStatus.Completed,
            CreatedAt = new DateTime(2025, 12, 10, 8, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2025, 12, 18, 16, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 4, Title = "Mobile Application Development Request",
            Description = "A mobile application compatible with iOS and Android needs to be developed for the customer portal. Detailed requirements are attached.",
            RequesterName = "Michael Johnson", Priority = Priority.High, Status = RequestStatus.Open,
            CreatedAt = new DateTime(2026, 2, 5, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 2, 5, 9, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 5, Title = "Firewall Rule Update",
            Description = "Firewall rules need to be updated due to the transition to a new microservice architecture. Waiting for approval from the security team.",
            RequesterName = "Sarah Williams", Priority = Priority.High, Status = RequestStatus.Cancelled,
            CreatedAt = new DateTime(2026, 2, 15, 11, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 2, 20, 9, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 6, Title = "ERP Module Integration",
            Description = "Real-time integration between the accounting module and the inventory management system is being requested.",
            RequesterName = "John Smith", Priority = Priority.High, Status = RequestStatus.InProgress,
            CreatedAt = new DateTime(2026, 2, 20, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 2, 25, 10, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 7, Title = "Software Test Environment Setup",
            Description = "An isolated test environment needs to be set up for the QA team. I am requesting a staging environment on Docker.",
            RequesterName = "Michael Johnson", Priority = Priority.High, Status = RequestStatus.InProgress,
            CreatedAt = new DateTime(2026, 3, 5, 8, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 3, 7, 11, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 8, Title = "System Backup Solution",
            Description = "A daily automated backup solution needs to be set up for critical databases and file servers. RPO target is 24 hours.",
            RequesterName = "James Brown", Priority = Priority.High, Status = RequestStatus.Open,
            CreatedAt = new DateTime(2026, 3, 10, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 3, 10, 9, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 9, Title = "SQL Server License Renewal",
            Description = "The corporate SQL Server license is expiring this month. It needs to be forwarded to the IT procurement department to initiate the renewal process.",
            RequesterName = "Emily Davis", Priority = Priority.High, Status = RequestStatus.InProgress,
            CreatedAt = new DateTime(2026, 1, 28, 10, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 2, 1, 9, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 10, Title = "Internal Network Security Audit",
            Description = "Unauthorized access attempts were detected on the internal network. A comprehensive security audit and penetration test are being requested.",
            RequesterName = "Sarah Williams", Priority = Priority.High, Status = RequestStatus.Completed,
            CreatedAt = new DateTime(2026, 3, 18, 8, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 3, 22, 17, 0, 0, DateTimeKind.Utc)
        },

        // ── Medium Priority ───────────────────────────────────────────────────
        new Request
        {
            Id = 11, Title = "VPN Access Permission",
            Description = "I am requesting a VPN account to access office systems from home within the scope of the remote work policy.",
            RequesterName = "Robert Wilson", Priority = Priority.Medium, Status = RequestStatus.InProgress,
            CreatedAt = new DateTime(2025, 12, 5, 10, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2025, 12, 8, 14, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 12, Title = "Test Automation Setup",
            Description = "End-to-end test automation infrastructure with Selenium and Cypress needs to be set up, including CI/CD pipeline integration.",
            RequesterName = "James Brown", Priority = Priority.Medium, Status = RequestStatus.Completed,
            CreatedAt = new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 1, 15, 16, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 13, Title = "Security Camera System Access",
            Description = "I am requesting monitoring access to the security camera system for warehouse management. Read-only access is sufficient.",
            RequesterName = "Sarah Williams", Priority = Priority.Medium, Status = RequestStatus.Open,
            CreatedAt = new DateTime(2026, 1, 10, 11, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 1, 10, 11, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 14, Title = "Remote Desktop Access Setup",
            Description = "Remote Desktop service needs to be configured to allow the field team to connect to office computers remotely.",
            RequesterName = "John Smith", Priority = Priority.Medium, Status = RequestStatus.Completed,
            CreatedAt = new DateTime(2026, 1, 20, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 1, 25, 14, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 15, Title = "Training Platform Integration",
            Description = "User synchronization between the internal LMS system and HR software is being requested.",
            RequesterName = "Lisa Anderson", Priority = Priority.Medium, Status = RequestStatus.InProgress,
            CreatedAt = new DateTime(2026, 2, 8, 10, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 2, 12, 11, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 16, Title = "Proxy Server Configuration",
            Description = "Company internet traffic needs to be routed through a proxy and a content filtering policy needs to be applied.",
            RequesterName = "James Brown", Priority = Priority.Medium, Status = RequestStatus.Completed,
            CreatedAt = new DateTime(2026, 2, 10, 8, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 2, 18, 16, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 17, Title = "Meeting Room Screen Sharing System",
            Description = "A wireless screen sharing system (Chromecast or Apple TV) is requested to be installed in the main meeting room.",
            RequesterName = "David Martinez", Priority = Priority.Medium, Status = RequestStatus.Completed,
            CreatedAt = new DateTime(2026, 2, 18, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 2, 28, 15, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 18, Title = "Internet Bandwidth Upgrade",
            Description = "The office internet connection is insufficient due to the growing remote team. An upgrade to 1 Gbps is being requested.",
            RequesterName = "Robert Wilson", Priority = Priority.Medium, Status = RequestStatus.Open,
            CreatedAt = new DateTime(2026, 2, 22, 10, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 2, 22, 10, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 19, Title = "Antivirus Software Renewal",
            Description = "The Endpoint Protection software license used company-wide will expire within 3 months. Renewal or selection of an alternative product needs to be decided.",
            RequesterName = "Jennifer Taylor", Priority = Priority.Medium, Status = RequestStatus.Open,
            CreatedAt = new DateTime(2026, 3, 1, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 3, 1, 9, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 20, Title = "Email Server Upgrade",
            Description = "Exchange Server 2016 end of support is approaching. Migration to Microsoft 365 or Exchange Server 2019 needs to be planned.",
            RequesterName = "Christopher Lee", Priority = Priority.Medium, Status = RequestStatus.InProgress,
            CreatedAt = new DateTime(2026, 3, 15, 10, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 3, 18, 11, 0, 0, DateTimeKind.Utc)
        },

        // ── Low Priority ──────────────────────────────────────────────────────
        new Request
        {
            Id = 21, Title = "Office Supplies Request",
            Description = "Basic office supply stock such as pens, notebooks, folders and toner for the accounting department is running low. An order needs to be placed.",
            RequesterName = "Jennifer Taylor", Priority = Priority.Low, Status = RequestStatus.Cancelled,
            CreatedAt = new DateTime(2025, 12, 15, 14, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2025, 12, 17, 10, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 22, Title = "Office Furniture Replacement",
            Description = "Replacement of workstations in the open office area on the 3rd floor with new ergonomic models is being requested.",
            RequesterName = "Lisa Anderson", Priority = Priority.Low, Status = RequestStatus.InProgress,
            CreatedAt = new DateTime(2025, 12, 25, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 1, 5, 10, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 23, Title = "Printer Periodic Maintenance",
            Description = "The laser printer on the accounting floor frequently experiences paper jam issues. A maintenance technician needs to visit.",
            RequesterName = "Christopher Lee", Priority = Priority.Low, Status = RequestStatus.Cancelled,
            CreatedAt = new DateTime(2026, 1, 5, 10, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 1, 6, 9, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 24, Title = "Widescreen Monitor Request",
            Description = "I am requesting a 27-inch 4K monitor for graphic design work. My current monitor is insufficient in terms of color accuracy.",
            RequesterName = "Robert Wilson", Priority = Priority.Low, Status = RequestStatus.Open,
            CreatedAt = new DateTime(2026, 1, 25, 11, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 1, 25, 11, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 25, Title = "Network Cabling Arrangement",
            Description = "The cable arrangement in the server room needs to be reorganized. The current state makes maintenance operations difficult.",
            RequesterName = "Jennifer Taylor", Priority = Priority.Low, Status = RequestStatus.Cancelled,
            CreatedAt = new DateTime(2026, 2, 1, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 2, 5, 10, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 26, Title = "Keyboard and Mouse Set",
            Description = "I am requesting an ergonomic wireless keyboard and mouse set. I experience wrist pain during prolonged work sessions.",
            RequesterName = "Christopher Lee", Priority = Priority.Low, Status = RequestStatus.Open,
            CreatedAt = new DateTime(2026, 2, 12, 14, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 2, 12, 14, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 27, Title = "Cloud Storage Expansion",
            Description = "My OneDrive storage is nearly full. An upgrade from 1 TB to 5 TB or provision of an alternative cloud storage solution is being requested.",
            RequesterName = "Emily Davis", Priority = Priority.Low, Status = RequestStatus.Completed,
            CreatedAt = new DateTime(2026, 2, 25, 10, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 3, 2, 14, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 28, Title = "Laptop Bag Request",
            Description = "I am requesting a waterproof business bag compatible with a 15.6-inch laptop for field visits.",
            RequesterName = "Lisa Anderson", Priority = Priority.Low, Status = RequestStatus.Cancelled,
            CreatedAt = new DateTime(2026, 3, 8, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 3, 9, 10, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 29, Title = "Desk Lamp Request",
            Description = "The lighting in the open office area is insufficient. I am requesting an LED desk lamp to improve work productivity.",
            RequesterName = "David Martinez", Priority = Priority.Low, Status = RequestStatus.Open,
            CreatedAt = new DateTime(2026, 3, 20, 10, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 3, 20, 10, 0, 0, DateTimeKind.Utc)
        },
        new Request
        {
            Id = 30, Title = "Stationery Set Renewal",
            Description = "Whiteboard markers and erasers for conference rooms have run out. A new set needs to be ordered.",
            RequesterName = "David Martinez", Priority = Priority.Low, Status = RequestStatus.Open,
            CreatedAt = new DateTime(2026, 3, 22, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 3, 22, 9, 0, 0, DateTimeKind.Utc)
        }
    ];
}
