# 🚀 FinalProject

Katmanlı mimari (Layered Architecture) kullanılarak geliştirilen, ASP.NET Core Web API tabanlı bir backend projesidir. Projede sürdürülebilir, ölçeklenebilir ve temiz bir mimari hedeflenmiştir.

## 🛠️ Teknolojiler

- ASP.NET Core Web API (.NET 10)
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- FluentValidation
- Autofac
- Swagger (OpenAPI)

---

## 📁 Proje Yapısı

```
📦 FinalProject
 ┣ 📂 Business
 ┣ 📂 Core
 ┣ 📂 DataAccess
 ┣ 📂 Entities
 ┣ 📂 WebAPI
 ┗ 📂 ConsoleUI
```

---

## ✨ Özellikler

- Kullanıcı kayıt ve giriş işlemleri
- JWT ile kimlik doğrulama
- CRUD operasyonları
- FluentValidation ile veri doğrulama
- Aspect Oriented Programming (AOP)
- Dependency Injection
- Generic Repository Pattern
- Swagger desteği

---

## 🚀 Kurulum

Projeyi klonlayın.

```bash
git clone https://github.com/beyzatalay0/FinalProject-staj.git
```

Proje dizinine geçin.

```bash
cd FinalProject-staj
```

Bağımlılıkları yükleyin.

```bash
dotnet restore
```

Projeyi çalıştırın.

```bash
dotnet run --project WebAPI
```

---

## 📖 API Dokümantasyonu

Uygulama çalıştıktan sonra Swagger arayüzüne aşağıdaki adresten erişebilirsiniz.

```
https://localhost:{PORT}/swagger
```

---

## 🏗️ Kullanılan Yazılım Prensipleri

- Layered Architecture
- SOLID Principles
- Repository Pattern
- Dependency Injection
- RESTful API Design

---

## 📌 Geliştirilmeye Açık Alanlar

- Unit Test
- Integration Test
- Docker
- Refresh Token
- Logging
- Pagination
