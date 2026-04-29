# 🔐 TCP Client-Server Application with AES Encryption (.NET)

## 📌 Overview

This project implements a **TCP-based Client-Server communication system** using **.NET 8**.
The system processes structured input, validates it against a predefined dataset, and responds dynamically.

Additionally, **AES encryption** is implemented to secure all communication between the client and server.

---

## 🚀 Features

- 🔌 TCP Socket Communication (Client ↔ Server)
- 🧠 Input Parsing & Validation (`SetA-Two` format)
- 📊 Data Lookup using structured in-memory dataset
- ⏱️ Dynamic Response (time sent N times with delay)
- ❌ Error Handling (`EMPTY` for invalid inputs)
- 🔐 End-to-End Encryption (AES)
- ⚡ Asynchronous Multi-client Handling
- 🧱 Modular Project Structure (Shared Service Layer)

---

## 🏗️ Project Structure

```
Socket/
│
├── TcpServer/          # TCP Server
├── TcpClient/          # TCP Client
├── Service/            # Shared logic (Encryption)
│   └── EncryptionService.cs
│
└── Socket.sln
```

---

## ⚙️ Technologies Used

- **Language:** C#
- **Framework:** .NET 8 (LTS)
- **Networking:** TCP (`TcpListener`, `TcpClient`)
- **Concurrency:** async/await
- **Encryption:** AES (CBC mode)
- **Encoding:** Base64

---

## 🧠 How It Works

### 📥 Input Format

```
SetName-KeyName
```

Example:

```
SetA-Two
```

---

### 📊 Dataset

| Set  | Values           |
| ---- | ---------------- |
| SetA | One=1, Two=2     |
| SetB | Three=3, Four=4  |
| SetC | Five=5, Six=6    |
| SetD | Seven=7, Eight=8 |
| SetE | Nine=9, Ten=10   |

---

### 🔁 Processing Flow

1. Client sends input → **Encrypted**
2. Server receives → **Decrypts**
3. Server validates input:
   - If valid → fetch value **N**
   - If invalid → return `EMPTY`

4. Server sends:
   - Current timestamp **N times**
   - 1-second delay between each
   - **Encrypted response**

5. Client receives → **Decrypts → Displays output**

---

## 🧪 Example

### ✅ Input

```
SetA-Two
```

### 📤 Output

```
2026-04-29 14:11:52
2026-04-29 14:11:53
```

---

### ❌ Invalid Input

```
SetX-One
```

### 📤 Output

```
EMPTY
```

---

## ▶️ How to Run

### 1️⃣ Start Server

```
cd TcpServer
dotnet run
```

---

### 2️⃣ Start Client (New Terminal)

```
cd TcpClient
dotnet run
```

---

### 3️⃣ Enter Input

```
SetA-Two
```

---

## 🔐 Encryption Details

- Algorithm: **AES (Advanced Encryption Standard)**
- Mode: **CBC (Cipher Block Chaining)**
- Padding: **PKCS7**
- Key Size: **256-bit**
- Encoding: **Base64**

### ⚠️ Note

- A **static key and IV** are used for simplicity.
- In production systems:
  - IV should be randomized per request
  - Keys should be securely stored (e.g., Key Vault)

---

## ⚡ Multi-Client Support

The server supports multiple clients using asynchronous handling:

```
Task.Run(() => HandleClientAsync(client));
```

---

## ⚠️ Limitations

- No message framing (assumes small payloads)
- Static encryption key/IV (for demo only)
- No persistent storage (in-memory dataset only)
- Basic console-based interaction

---

## 🚀 Future Improvements

- Implement message framing (length-prefix protocol)
- Use secure key management (environment/config)
- Add structured logging
- Add unit/integration tests
- Containerization (Docker)
- Convert to microservice (optional)

---

## 📌 Summary

This project demonstrates:

- Low-level socket programming
- Backend system design
- Secure communication practices
- Asynchronous programming
- Clean modular architecture

---

> This assignment showcases practical backend engineering beyond standard REST APIs by implementing a secure TCP-based communication system.
