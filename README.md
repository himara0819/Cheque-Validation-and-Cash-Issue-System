# 🏦 Cheque Validation System

A desktop-based banking application developed using **C# Windows Forms** and **SQL Server** to automate cheque processing, validation, and cash issuing. The system uses **OCR (Optical Character Recognition)** with **Emgu CV** and **Tesseract OCR** to extract cheque information automatically, reducing manual data entry and improving processing accuracy.

---

## 📌 Features

- 🔐 Secure Login System
- 👤 Customer Management
- 💳 Account Management
- 📖 Cheque Book Management
- 🖼️ Cheque Scanning
- 🔍 OCR-based Cheque Data Extraction
- ✅ Cheque Validation
- ❌ Returned Cheque Management
- 💵 Cash Issue Management
- 📊 Reports and Transaction History
- 🎨 Modern User Interface using Guna UI2

---

## 🛠️ Technologies Used

### Frontend
- C#
- Windows Forms (.NET)
- Guna UI2

### Backend
- SQL Server
- ADO.NET

### OCR & Image Processing
- Emgu CV
- Tesseract OCR

### Development Tools
- Visual Studio 2026
- SQL Server Management Studio (SSMS)

---

## ⚙️ System Workflow

1. Customer and account information are managed.
2. A cheque book is issued to a customer account.
3. A cheque image is scanned into the system.
4. Emgu CV preprocesses the image.
5. Tesseract OCR extracts cheque details.
6. Extracted information is automatically populated.
7. The cheque is validated against the database.
8. Valid cheques proceed to cash issuing.
9. Invalid cheques are recorded in the Returned Cheque module.
10. Reports are generated for monitoring and auditing.

---

## 📂 Project Modules

- Login Module
- Dashboard
- Customer Management
- Account Management
- Cheque Book Management
- Cheque Scanning
- OCR Processing
- Cheque Validation
- Returned Cheque Management
- Cash Issue Management
- Reports

---

## 🚀 Installation

### Prerequisites

- Visual Studio 2022
- .NET Framework
- SQL Server
- SQL Server Management Studio (SSMS)

### Required NuGet Packages

- Microsoft.Data.SqlClient
- Emgu.CV
- Emgu.CV.Bitmap
- Emgu.CV.runtime.windows
- Tesseract
- Guna.UI2.WinForms
- LiveChartsCore
- LiveChartsCore.SkiaSharpView.WinForms

---

## 🗄️ Database Setup

1. Open SQL Server Management Studio.
2. Create a database named:

```
ChequeValidationDB
```

3. Execute the provided SQL script to create the required tables.
4. Update the SQL Server connection string in the project.

Example:

```csharp
Data Source=YOUR_SERVER;
Initial Catalog=ChequeValidationDB;
Integrated Security=True;
TrustServerCertificate=True;
```

---

## ▶️ Running the Project

1. Clone the repository.

```bash
git clone https://github.com/your-username/ChequeValidationSystem.git
```

2. Open the solution in Visual Studio.

3. Restore NuGet packages.

4. Configure the SQL Server connection string.

5. Build and run the project.

---

## 🎯 Future Improvements

- Signature Matching using AI
- QR Code Verification
- Mobile Banking Integration
- Email & SMS Notifications
- Multi-Branch Support
- Role-Based Access Control
- Cloud Database Integration

---

## 👨‍💻 Developed By

**Himara Liyanage**

BSc in Physical Science (Statistics & Computer Science)
---

## 📄 License

This project is developed for educational and academic purposes.
