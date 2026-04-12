# GlobalConnect Application Security Audit and Migration

## Project Overview
This project focuses on a comprehensive security audit and database migration of the GlobalConnect recruitment portal. The primary objective was to modernize the legacy system by migrating the database from SQLite to a secure MySQL 8.0 environment and mitigating critical security vulnerabilities identified in the OWASP Top 10 (2021).

## Key Features
- **Role-Based Access Control (RBAC)**: Differential access for Administrators and Standard Users.
- **Secure Job Search**: A search module protected against SQL Injection and XSS attacks.
- **Validated File Upload**: Secure resume submission system with strict file extension filtering.
- **Administrative Dashboard**: A restricted interface for managing internal data and monitoring system security.

## Technical Stack
- **Framework**: ASP.NET (C#)
- **Database**: MySQL 8.0
- **Security Methodology**: OWASP Top 10, Manual Pentesting, Automated Scanning (OWASP ZAP)
- **Encryption**: BCrypt for secure credential storage

## Security Enhancements (OWASP Top 10)
- **A01: Broken Access Control**: Implemented server-side session verification to prevent Insecure Direct Object Reference (IDOR) attacks and unauthorized access to administrative functions.
- **A02: Cryptographic Failures**: Migrated plain-text passwords to secure hashes using BCrypt, ensuring data protection even in the event of a database breach.
- **A03: Injection**: Utilized Parameterized Queries for all search and authentication modules to neutralize SQL Injection and Reflected XSS.
- **A04: Insecure Design (File Upload)**: Established a whitelist-based validation system allowing only safe document types (PDF, XLSX, TXT) to prevent Remote Code Execution (RCE).
- **A05: Security Misconfiguration**: Hardened the application environment via Web.config by enabling HttpOnly cookie flags and suppressing sensitive server headers.
- **A09: Security Logging and Monitoring Failures**: Refined application logging to ensure that sensitive user credentials are never stored in plain text within server logs.

## Demo Credentials
The following accounts are provided for demonstration and grading purposes:

| User Role | Email | Password |
| :--- | :--- | :--- |
| **Administrator** | matthew@test.com | password1234 |
| **Standard User** | test@test.com | password1111 |

## Database Connection
The application is pre-configured to connect to the following local MySQL environment:
- **Database Name**: globalConnect
- **Username**: root
- **Host**: localhost:3306

## Developer
- **Matthew (Sungmin) Leem**
Software Engineering Technology, Conestoga College
- **Zumhliansang (Lian) Lungler**
Software Engineering Technology, Conestoga College
