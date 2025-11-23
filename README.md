# Blazor E-Commerce Shop

An educational Blazor (.NET 10) server-side e-commerce sample showcasing a simple product catalog, shopping cart, checkout workflow, and order history – all backed by in-memory services (no database) for clarity and rapid iteration.

## Features
- Product Catalog: Category filtering, product detail pages with stock state.
- Shopping Cart: Add, remove, update quantities, live badge in navigation.
- Checkout Flow: Customer info form with validation, order confirmation page.
- Order Management: In-memory order history listing and detail view.
- Responsive UI: Bootstrap-based layout; placeholder images for products.
- State Management: Cart tracked per scoped session; products & orders via singleton services.

## Tech Stack
- .NET 10 / ASP.NET Core
- Blazor Server (interactive server render mode)
- Razor Components
- Dependency Injection (built-in DI)
- Bootstrap (static assets in `wwwroot`)

## Project Structure
```
Components/
	Layout/ (MainLayout, NavMenu with cart badge)
	Pages/  (Home, Products, ProductDetail, Cart, Checkout, Orders, OrderConfirmation, Error, NotFound)
Models/   (Product, Category, CartItem, Order, OrderItem, Customer)
Services/ (ProductService, CartService, OrderService)
wwwroot/  (Static assets, css, bootstrap lib)
Program.cs (Service registration & pipeline)
```

## Getting Started
### Prerequisites
- .NET SDK 10.x installed
- Windows, macOS, or Linux

### Restore & Build
```cmd
dotnet restore
dotnet build
```

### Run the App
```cmd
dotnet run
```
Then browse to: `https://localhost:5001` (or the URL printed in the console).

## Usage Walkthrough
1. Navigate to Products: Browse catalog, filter by category.
2. View Product: Adjust quantity, add to cart.
3. Open Cart: Update quantities, remove items, proceed to checkout.
4. Checkout: Enter customer details; place order.
5. Order Confirmation: View summary; navigate to Orders for history.

## Design Notes
- In-Memory Storage: No persistence layer; restarting clears orders & cart.
- Images: Placeholder image URLs; replace with real CDN paths or local files.
- Validation: Basic DataAnnotations on checkout form model.
- Services Lifetimes:
	- `ProductService` & `OrderService` as singletons (static catalog & order storage).
	- `CartService` scoped (per user connection/session).

## Extending the Sample
Potential next steps to evolve toward production readiness:
- Add Entity Framework Core with a database (SQL Server / SQLite / PostgreSQL).
- Implement authentication & user accounts (ASP.NET Core Identity / external providers).
- Persist cart per authenticated user; support guest → account conversion.
- Add image management (Azure Blob Storage / AWS S3 / local file store).
- Introduce discount codes, inventory reservation, and payment integration.
- Add administrative dashboard (CRUD for products & categories, order status management).
- Replace in-memory services with repository + CQRS or minimal API endpoints.

## Testing Ideas
- Unit test services (pricing totals, order creation logic).
- BUnit tests for cart interactions & component rendering.
- Validation tests for checkout form.


