# GlobalConnect Security Audit Project

## 1. Project Overview
This repository contains the source code for the GlobalConnect application, representing a comprehensive security audit and remediation project. The primary objective of this project was to identify, analyze, and patch critical security vulnerabilities based on the OWASP Top 10 framework, while migrating the underlying database infrastructure to a secure MySQL 8.0 environment.

## 2. Security Mitigations (OWASP Top 10)
We successfully identified and resolved 7 critical vulnerabilities within the application architecture. The specific mitigations implemented are as follows:

* **SQL Injection (A03:2021 - Injection):** Replaced vulnerable inline SQL concatenation with secure Parameterized Queries using `MySql.Data` to prevent malicious SQL execution across all database interactions.
* **Broken Access Control / IDOR (A01:2021):** Enforced strict server-side session and cookie validation on the `Orders.aspx` endpoint to prevent Insecure Direct Object Reference (IDOR) attacks.
* **Insecure File Upload (A04:2021 - Insecure Design):** Implemented a rigorous server-side allow-list for file extensions, permitting only `.pdf`, `.xls`, `.xlsx`, and `.txt` files to mitigate malicious script execution risks.
* **Cryptographic Failures (A02:2021):** Integrated robust BCrypt hashing algorithms for secure password storage and authentication workflows.
* **Cross-Site Scripting / XSS (A03:2021 - Injection):** Applied proper server-side output encoding to sanitize user inputs and prevent the execution of injected malicious scripts.
* **Security Misconfiguration (A05:2021):** Hardened `Web.config` settings by disabling detailed custom errors and removing unnecessary debug configurations in the production environment.
* **Unvalidated Redirects and Forwards:** Secured internal navigation workflows and verified destination URLs to prevent phishing and unauthorized external routing.

## 3. Technology Stack
* **Frontend:** ASP.NET Web Forms (.aspx), HTML, CSS, JavaScript
* **Backend:** C# (.NET Framework)
* **Database:** MySQL 8.0 (Relational Database Architecture)
* **Testing & Audit:** OWASP ZAP (Zed Attack Proxy)

## 4. Repository Structure Highlights
* `/WebGoatCoins/`: Contains the primary user interface and remediated endpoints (`MainPage.aspx`, `Orders.aspx`, `CustomerLogin.aspx`).
* `/App_Code/DB/`: Contains the `MySqlDbProvider.cs` data access layer, featuring the implemented parameterized queries.
* `/Resources/Master-Pages/`: Contains the `Site.Master` file defining the secure user navigation flow.
