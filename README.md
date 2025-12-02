# Serverless Washroom Status Tracker (QR Code System)

## Project Overview
This solution provides a public-facing digital signage system for an organization's washrooms. By scanning a unique QR code located on the inside of the washroom door, visitors can instantly view the last confirmed cleaning time for that specific location.

**Key Features:**
* **Decoupled Architecture:** Separates the physical signage (QR Codes) from the data source, allowing backend migrations without reprinting QR codes.
* **Serverless Efficiency:** Uses Azure Functions and Blob Storage to run at near-zero cost.
* **Security First:** Input validation and proxy patterns prevent direct access to internal storage.

## Architecture
* **Frontend:** Static HTML/JS hosted in Azure Blob Storage (`$web` container).
* **Backend:** Azure Function Proxy (C# .NET 10 Isolated).
* **Data Source:** JSON files in Blob Storage, generated automatically by Power Automate flow.

## Security Implementation
* **CORS:** The Azure Function API is strictly allow-listed to accept requests *only* from the specific static website URL.
* **Input Validation:** The API acts as a secure proxy, validating all Washroom IDs against a strict Regex allow-list before querying storage.
* **Resource Quotas:** Configured with a daily execution limit (300 GB-Sec) to mitigate potential billing abuse or DDoS attempts.
* **Storage Access:** Utilizes public read-only blob access for high-performance retrieval, gated behind the API proxy.

## Deployment Instructions

### 1. Frontend (Static Web App)
The frontend consists of a single `index.html` file.
* **Update:** Manually upload `index.html` to the Azure Storage `$web` container via the Azure Portal.

### 2. Backend (Azure Function)
The backend is a C# .NET 10 Isolated Function.
1.  Open the solution in **Visual Studio**.
2.  Right-click the **WashroomApiProxy** project in the Solution Explorer.
3.  Select **Publish**.
4.  Select the existing Azure Connection profile (`washroom-api-proxy`).
5.  Click **Publish** to deploy the latest C# code to the cloud.

---
*Note: This repository is for demonstration purposes. Sensitive information has been removed.*
