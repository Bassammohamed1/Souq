# 🛒 Souq — E-Commerce Web Application

**Souq** is a feature-rich e-commerce web application built using **ASP.NET Core 8 MVC, C#, and SQL Server**, designed to provide a comprehensive online shopping experience.

The platform combines product discovery, shopping cart and wishlist management, flexible promotional campaigns, customer reviews, multiple payment methods, and real-time customer support.

Beyond the shopping experience, Souq includes an administrative dashboard for managing the platform's operations, monitoring revenue, and analyzing website activity.

The project focuses on applying practical backend engineering concepts, clean architecture, third-party integrations, and automated testing.

---

# ✨ Key Features

## 🔐 1. Authentication & Authorization

- User authentication and account management using ASP.NET Core Identity.
- Role-based authorization.
- User management and role administration.
- Protected administrative functionality.

**Advantages:**
- Provides controlled access to application functionality.
- Separates customer and administrative responsibilities.
- Uses ASP.NET Core Identity for account and authentication management.

## 🛍️ 2. Product Catalog & Management

- Product management.
- Product categorization.
- Product discovery and browsing.
- Product sorting and filtering.
- Administrative product management.

**Advantages:**
- Organizes products into a manageable catalog.
- Makes product discovery easier.
- Supports administrative control over the store's inventory catalog.

## 🔎 3. Smart Product Search

Implemented advanced product search using:

- Fuzzy matching.
- Keyword relevance.
- Search result sorting.
- Filtering by relevant product criteria.

**Advantages:**
- Makes searching more flexible than exact keyword matching alone.
- Helps users discover relevant products despite variations in search terms.
- Improves product discoverability across the catalog.

## ❤️ 4. Wishlist & Shopping Cart

- Add and remove products from the wishlist.
- Add products to the shopping cart.
- Manage cart contents.
- Organize selected products before checkout.

**Advantages:**
- Allows customers to save products for later.
- Provides a convenient shopping experience.
- Separates product discovery from purchasing decisions.

## 🎁 5. Flexible Promotions & Discount Engine

Supports multiple promotional mechanisms:

- Fixed-amount discounts.
- Percentage-based discounts.
- Promotional codes.
- Buy One Get One Free (BOGO) offers.

**Advantages:**
- Supports different marketing strategies.
- Provides flexibility in creating promotional campaigns.
- Allows the store to implement multiple discount approaches.

## ⭐ 6. Ratings & Reviews

- Customers can rate products.
- Customers can submit product reviews.
- Aggregated product rating scores.

**Advantages:**
- Helps customers evaluate products before purchasing.
- Provides user-generated feedback.
- Offers an aggregated indication of product ratings.

## 💳 7. Multiple Payment Methods

Integrates multiple payment approaches:

**PayPal**
- Online payment through PayPal integration.

**Stripe**
- Online payment processing through Stripe integration.

**Cash on Delivery (COD)**
- Supports customers who prefer paying when receiving their orders.

**Advantages:**
- Offers different payment options.
- Supports online and offline payment preferences.
- Integrates external payment providers into the shopping workflow.

## 💬 8. Real-Time Customer Support Chat

Implemented real-time customer communication using **ASP.NET Core SignalR**.

Key capabilities:
- Live communication between customers and support.
- Real-time message delivery.
- Interactive customer-support experience.

**Advantages:**
- Enables immediate communication without traditional polling.
- Improves responsiveness in customer support.
- Demonstrates real-time communication using WebSockets and SignalR's supported transports.

## 📊 9. Administrative Dashboard & Analytics

Provides administrative capabilities for managing:

- Orders.
- Products.
- Offers.
- Users.
- Roles.

The dashboard also provides:
- Total revenue tracking.
- Website analytics.

**Advantages:**
- Centralizes store administration.
- Provides visibility into business activity.
- Helps administrators monitor important store metrics.
- Simplifies management of products, orders, and promotional campaigns.

## 📧 10. Email Notifications

Supports automated email notifications for important application events:

- Registration confirmation.
- Payment receipts.
- New offer alerts.

**Advantages:**
- Keeps customers informed about important events.
- Improves communication between the platform and its users.
- Reduces the need for customers to manually check for updates.

---

# 🏗️ Architecture — Onion Architecture

Souq follows **Onion Architecture** to separate application responsibilities and improve maintainability and testability.

## Solution Structure

```text
Souq/
│
├── PresentationLayer/
│   └── MVC Controllers, Views and UI
│
├── ApplicationLayer/
│   └── Application Services and Interfaces
│
├── DomainLayer/
│   └── Domain Entities and Business Models
│
├── InfrastructureLayer/
│   └── Data Access and Repository Implementations
│
├── SouqTests/
│   └── Automated Unit Tests
│
├── Dockerfile
├── docker-compose.yml
├── .github/
│   └── workflows/
│
└── Souq.sln
```

## Layer Responsibilities

**Presentation Layer**
- Handles HTTP requests and responses.
- Contains MVC controllers and views.
- Manages user interaction.

**Application Layer**
- Contains application services and abstractions.
- Coordinates application operations.
- Keeps business operations separate from presentation concerns.

**Domain Layer**
- Contains core domain entities and business concepts.
- Defines the fundamental structure of the application.

**Infrastructure Layer**
- Implements data access and persistence.
- Provides concrete implementations of application abstractions.
- Handles external infrastructure integrations.

## Design Patterns & Principles

- Onion Architecture.
- Repository Pattern.
- Unit of Work Pattern.
- Dependency Injection.
- Separation of Concerns.
- Dependency Inversion.

---

# 🧪 Testing & Quality Assurance

Souq includes a dedicated automated testing project.

Testing technologies:

- **xUnit:** Unit testing framework.
- **FakeItEasy:** Mocking dependencies.
- **Entity Framework Core InMemory:** Isolated database testing.

Testing practices:
- Arrange–Act–Assert (AAA) pattern.
- Testing application behavior.
- Mocking dependencies to isolate components.
- Testing database-dependent functionality using an in-memory provider.

**Benefits:**
- Improves confidence in application behavior.
- Helps detect regressions.
- Makes application components easier to test independently.

---

# 🐳 Containerization

The repository includes:
- Dockerfile.
- Docker Compose configuration.
- Docker ignore configuration.

These provide a foundation for packaging and running the application in containers.

---

# 🛠️ Technology Stack

| Category | Technologies |
|---|---|
| Programming Language | C# |
| Framework | ASP.NET Core 8 MVC |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Architecture | Onion Architecture |
| Authentication | ASP.NET Core Identity |
| Real-Time Communication | SignalR |
| Payments | PayPal API, Stripe API |
| Email | SMTP |
| Testing | xUnit |
| Mocking | FakeItEasy |
| Database Testing | EF Core InMemory |
| Frontend | HTML, CSS, JavaScript |
| Containerization | Docker, Docker Compose |

---

# 🚀 Live Demo

Explore the application:

**[Souq — Live Application](https://souqq.runasp.net)**

---

# 💡 What Makes Souq Stand Out?

Souq combines several important aspects of backend development within a single e-commerce application:

- Third-party payment gateway integrations.
- Real-time communication using SignalR.
- Advanced search and product discovery.
- Flexible promotional and discount mechanisms.
- Customer ratings and reviews.
- Administrative analytics and revenue tracking.
- Role-based access control.
- Automated unit testing.
- Layered architecture and separation of concerns.

The project demonstrates how different application components can work together to provide a complete e-commerce experience.

---

# 📌 Project Goals

Souq was developed to apply ASP.NET Core MVC and backend engineering concepts to a practical e-commerce domain, with emphasis on application architecture, business logic, integrations, and software quality.

**Developed by Bassam Mohamed**

GitHub: https://github.com/Bassammohamed1/Souq

---

# 📄 License

MIT License.# 🛒 E-Commerce Platform

![.NET](https://img.shields.io/badge/.NET-8.0-blueviolet?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Professional-green?logo=csharp)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-ORM-success)
![SignalR](https://img.shields.io/badge/SignalR-RealTime-blue)
![License](https://img.shields.io/badge/License-MIT-yellow)
![Tests](https://img.shields.io/badge/Tests-xUnit%20%2B%20FakeItEasy-success)

> A scalable, feature-rich e-commerce platform with **real-time communication**, advanced analytics, flexible promotions, and secure payment integrations.

---

## 📌 Features

### 🏗 Architecture & Quality
- **Onion Architecture** for maintainability and scalability.
- **Unit Testing** with **xUnit** & **FakeItEasy**.
- **Entity Framework Core** for efficient ORM mapping.

### 💬 Real-Time Communication
- **SignalR**-powered live chat between customers and support.

### 📊 Admin Dashboard
- Manage **Orders, Offers, Products, Roles, Users**.
- Track **Total Revenue** & **Website Analytics**.

### 💡 Promotions & Offers
- Fixed & Percentage Discounts.
- Promo Codes.
- Buy-One-Get-One-Free deals.

### ❤️ Customer Experience
- Wishlist & Shopping Cart.
- Advanced Search (fuzzy + keyword relevance).
- Sorting by Price, Date, Rating.
- Ratings & Reviews with aggregated scores.

### 💳 Payments
- PayPal, Stripe, and Cash on Delivery.

### 📧 Email Notifications
- Registration confirmation.
- Payment receipts.
- New offer alerts.

---

## 🛠 Tech Stack
| Layer | Technology |
|-------|------------|
| **Backend** | C#, ASP.NET Core 8 |
| **Database** | SQL Server, EF Core |
| **Real-Time** | SignalR |
| **Testing** | xUnit, FakeItEasy |
| **Payments** | PayPal API, Stripe API |
| **Email** | SMTP |

---

## 📐 Architecture

[Client] → [ASP.NET Core MVC] → [Application Layer] → [Domain Layer] → [Infrastructure Layer] → [SQL Server]

*(Onion Architecture ensures separation of concerns and testability.)*

---

## 🧪 Testing & Quality Assurance
- **AAA** (Arrange–Act–Assert) pattern.
- **xUnit** unit tests for core features.
- **InMemory Database** for safe DB testing.
- **FakeItEasy** for mocking dependencies.

---

## 🌐 Live Demo

🔗 [Souq Live](https://souqq.runasp.net/)

---
## 📄 License

MIT License
