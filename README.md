# Inventory Management API

## About the Project

I built this Inventory Management API using ASP.NET Core 10, Entity Framework Core 10, and SQL Server.

The main idea behind this project is to make basic inventory operations easier to manage through APIs. It allows users to manage products, categories, and suppliers, while also keeping track of stock coming in and going out.

One important part of this project is that every stock adjustment is recorded as a transaction. This makes it easier to check previous stock changes and maintain an inventory history.

## Technologies Used

- C# and ASP.NET Core 10
- Entity Framework Core 10
- Microsoft SQL Server
- LINQ
- REST API
- Swagger / OpenAPI
- GitHub Copilot

## Features

- **Product Management:** Create, view, update, search, filter, and delete products.
- **Category Management:** Organize products into categories.
- **Supplier Management:** Store and manage supplier information.
- **Stock Management:** Add stock and remove available stock.
- **Transaction History:** Keep a record of stock-in and stock-out operations.
- **Low Stock Tracking:** Identify products whose available quantity has reached or fallen below their reorder level.
- **Inventory Summary:** View product count, total available units, inventory value, and low-stock product count.
- **Input Validation:** Handle invalid requests and prevent incorrect stock adjustments.

## Project Structure

The project is organized into separate folders to keep the code manageable and easier to maintain.

| Folder | Purpose |
|---|---|
| Controllers | Handles incoming API requests |
| Data | Contains the EF Core DbContext |
| DTOs | Defines request and response objects |
| Models | Contains product, category, supplier, and transaction entities |
| Repositories | Handles database operations |
| Services | Contains the application's business logic |
| Middleware | Handles API exceptions |
| Properties | Contains development launch settings |

## Database Design

I used Entity Framework Core with SQL Server to store the inventory information.

The database contains four main entities:

- **Product:** Stores product details, price, SKU, available quantity, and reorder level.
- **Category:** Groups related products.
- **Supplier:** Stores supplier and contact information.
- **InventoryTransaction:** Records stock-in and stock-out operations.

The relationships between these entities are configured using Fluent API in `InventoryDbContext`.

I also added constraints and indexes to improve data consistency and query performance. EF Core migrations are used to create and update the database schema.

## Important Implementation Details

- Products are linked to their respective categories and suppliers.
- A newly created product starts with zero stock. Stock is added separately through the inventory API.
- Stock-out operations cannot remove more units than are currently available.
- Each successful stock adjustment creates a transaction record.
- Product stock updates and transaction records are saved together.
- Products with transaction history cannot be deleted.
- Read-only queries use `AsNoTracking()` to avoid unnecessary entity tracking.
- LINQ projections are used to return only the required data.
- Search and filtering can be combined using product name, SKU, category, and supplier.
- A row-version property helps protect against conflicting concurrent updates.

## Getting Started

### Prerequisites

Make sure you have the following installed:

- .NET 10 SDK
- Microsoft SQL Server
- Visual Studio Code or another C# editor
- EF Core command-line tool (`dotnet-ef`)

### 1. Clone the Repository

```powershell
git clone https://github.com/Abinithi13/InventoryManagementAPI.git
cd InventoryManagementAPI
```

Replace the repository URL with your actual GitHub repository URL.

### 2. Configure the Database

Update the `InventoryDatabase` connection string in `appsettings.json` to match your SQL Server instance.

My development connection string uses:

```text
Server=ABINITHI-13;Database=InventoryManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

If you use a different SQL Server instance, update the server name accordingly.

### 3. Restore Dependencies

```powershell
dotnet restore
```

### 4. Apply Database Migrations

Install the EF Core tool if it is not already installed:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.1
```

Apply the existing migration:

```powershell
dotnet ef database update
```

This creates the database tables and applies the configured seed data.

### 5. Run the Application

```powershell
dotnet run
```

The API runs locally at:

```text
http://localhost:5128
```

Open Swagger UI to explore and test the endpoints:

**http://localhost:5128/swagger**

## API Endpoints

All endpoints are available under `/api`.

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Products` | Get all products, with optional search and filters |
| GET | `/api/Products/low-stock` | View products with low stock |
| GET | `/api/Products/{id}` | Get product details |
| POST | `/api/Products` | Create a product |
| PUT | `/api/Products/{id}` | Update product details |
| DELETE | `/api/Products/{id}` | Delete a product |
| GET | `/api/Categories` | Get all categories |
| GET | `/api/Categories/{id}` | Get category details |
| POST | `/api/Categories` | Create a category |
| PUT | `/api/Categories/{id}` | Update a category |
| DELETE | `/api/Categories/{id}` | Delete a category |
| GET | `/api/Suppliers` | Get all suppliers |
| GET | `/api/Suppliers/{id}` | Get supplier details |
| POST | `/api/Suppliers` | Create a supplier |
| PUT | `/api/Suppliers/{id}` | Update a supplier |
| DELETE | `/api/Suppliers/{id}` | Delete a supplier |
| POST | `/api/Inventory/stock-in` | Add stock |
| POST | `/api/Inventory/stock-out` | Remove stock |
| GET | `/api/Inventory/products/{productId}/transactions` | View transaction history |
| GET | `/api/Inventory/summary` | View inventory summary |

### Example: Create a Product

```json
{
  "sku": "KEYBOARD-001",
  "name": "USB Keyboard",
  "description": "Full-size wired keyboard",
  "unitPrice": 29.99,
  "reorderLevel": 5,
  "categoryId": 2,
  "supplierId": 2
}
```

### Example: Stock Adjustment

```json
{
  "productId": 2,
  "quantity": 3,
  "unitCost": 18.50,
  "reference": "PO-1042",
  "notes": "Receiving shipment"
}
```

The same request format is used for both stock-in and stock-out operations.

## Testing

I tested the API using Swagger UI and checked the responses from the different endpoints.

Some of the operations I verified include:

- Creating and retrieving products.
- Adding stock to a product.
- Removing stock and checking the updated quantity.
- Viewing inventory transaction history.
- Checking the low-stock products list.
- Retrieving the overall inventory summary.
- Trying to remove more stock than available and verifying that the API returns `400 Bad Request`.

The API also handles invalid input, missing records, duplicate names, and attempts to delete categories or suppliers that are still linked to products.

## GitHub Copilot Assistance

I used GitHub Copilot during development to speed up implementation and understand some of the EF Core concepts.

Some of the prompts I used included:

- "Create entity models for products, categories, suppliers, and inventory transactions with the required relationships."
- "Configure Entity Framework Core Fluent API relationships, indexes, decimal precision, and check constraints."
- "Help write LINQ queries for product search, filtering, low-stock products, and inventory summaries."
- "Generate an initial EF Core migration based on the configured DbContext."

I reviewed the generated code, made adjustments where needed, and tested the API using Swagger.


## Demo

I have uploaded a video walkthrough demonstrating the main features and API operations of this project.

[Watch the Inventory Management API Demo on YouTube](https://youtu.be/lLjv6-e1wpI)


## What I Learned

While working on this project, I got practical experience with building REST APIs using ASP.NET Core and connecting them to SQL Server through Entity Framework Core.

I also learned more about entity relationships, Fluent API configuration, migrations, LINQ queries, repository and service patterns, and handling inventory transactions safely.

This project helped me understand how different parts of a backend application work together in a practical scenario.