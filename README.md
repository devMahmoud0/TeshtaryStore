# 🛒 Teshtary Store – E-Commerce Project

An e-commerce project built with a 3-tier architecture.

> ⚠️ **Project status: Work in progress.** See the [Progress](#-progress) section for the latest updates.

---

## 🛠️ Tech Stack

- **Language:** C#
- **Database:** Microsoft SQL Server
- **Architecture:** 3-Tier (Presentation, Business Logic, Data Access)

---

## ✨ Features

| Module | Description | Status |
|--------|-------------|--------|
| Database Design | ERD of the store database | ✅ Done |
| Data Access Layer | Database access for the application | 🚧 In progress |
| Business Logic Layer | Business rules | ⬜ Not started |
| Presentation Layer | User interface | ⬜ Not started |

**Legend:** ✅ Done · 🚧 In progress · ⬜ Not started

---

## 📈 Progress

### Latest Update

- Completed data access for Carts, Orders, Payments and OrderAddresses.

**In progress / next:**

- Data Access Layer (currently in development)

### Update 1

- Designed the database ERD.
- Started working on the Data Access Layer.
- Set up the `TeshtaryStore` solution with three projects.
- Added data access classes for People, Phones, Users, Customers, Countries and Addresses, plus a data access settings class.

### Changelog

| Update | Changes |
|--------|---------|
| 2 | Data access for Carts, Orders, Payments and OrderAddresses |
| 1 | Database ERD; set up the 3-project solution; started the Data Access Layer |

---

## 📸 Screenshots

### Database ERD

![Teshtary Store ERD](Screenshots/EcomERD.png)

| Area | Tables |
|------|--------|
| People and accounts | People, Phones, Users, Customers |
| Addresses | Countries, Addresses |
| Catalog | Products, Product Images, Categories, Brands |
| Cart | Carts, Cart Items |
| Orders and payments | Orders, Order Items, OrderAddresses, Payments |
| Reviews | Reviews |

---

## 📁 Project Structure

```
TeshtaryStore (solution)
├── PresentationLayer
├── BusinessLayer
├── DataAccessLayer
├── Screenshots
```

---

## 🗺️ Roadmap

- [x] Database design (ERD)
- [ ] Data Access Layer
- [ ] Business Logic Layer
- [ ] Presentation Layer

---

## 👤 Author

**Mahmoud Abdelhady** – [LinkedIn](https://linkedin.com/in/mahmoud-abdelhady1/) | [GitHub](https://github.com/devMahmoud0)