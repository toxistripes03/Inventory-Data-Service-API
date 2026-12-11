\# Inventory Data Service API



\## Project Overview



A custom ADO.NET data service built using ASP.NET Core Web API and SQL Server. The application provides inventory management functionality with efficient database operations, transaction management, disconnected data retrieval, and in-memory caching.



\## Features



\- Complete CRUD operations for product management.

\- Connected ADO.NET model using SqlConnection, SqlCommand, and SqlDataReader.

\- Disconnected data retrieval using SqlDataAdapter and DataSet.

\- Parameterized SQL queries to prevent SQL injection.

\- Multi-table transactions with commit and rollback.

\- Product stock management and stock history tracking.

\- In-memory caching with configurable expiration.

\- Automatic cache invalidation after database modifications.

\- Interactive API testing using Swagger.

\- JSON responses and input validation.



\## Technologies Used



\- C#

\- .NET 10

\- ASP.NET Core Web API

\- ADO.NET

\- Microsoft SQL Server LocalDB

\- Microsoft.Data.SqlClient

\- IMemoryCache

\- Swagger UI

\- Visual Studio

\- Git and GitHub



\## REST API Endpoints



| Method | Endpoint | Description |

|---|---|---|

| GET | /api/Products | Retrieve all products |

| GET | /api/Products/{id} | Retrieve a product by ID |

| POST | /api/Products | Create a product |

| PUT | /api/Products/{id} | Update product details |

| DELETE | /api/Products/{id} | Delete a product |

| PUT | /api/Products/{id}/stock | Update stock quantity |

| GET | /api/Products/{id}/history | Retrieve stock history |



\## Database Design



The application uses the InventoryServiceDB database with two tables:



\- \*\*Products:\*\* Stores product names, categories, prices, quantities, and creation timestamps.

\- \*\*StockHistory:\*\* Stores stock modifications, previous quantities, updated quantities, and timestamps.



\## Caching Strategy



The application uses IMemoryCache to reduce repeated database queries. Product data is cached for five minutes by default. The expiration duration can be configured in appsettings.json.



The cache is invalidated after successful create, update, delete, and stock update operations.



\## Transaction Management



Database transactions ensure that product modifications and associated stock history records are committed together. If an operation fails, the transaction is rolled back to maintain data integrity.



\## Installation and Setup



1\. Clone or download this repository.

2\. Install the .NET 10 SDK and SQL Server LocalDB.

3\. Open the solution in Visual Studio.

4\. Restore the NuGet packages.

5\. Execute DatabaseSetup.sql on SQL Server LocalDB to create the database and sample records.

6\. Verify the database connection string in appsettings.json.

7\. Build and run the application.

8\. Open the application's localhost URL followed by /swagger.



\## Testing



The project was tested locally using Swagger UI for CRUD operations, stock updates, stock history retrieval, and memory caching. SQL transaction rollback was also tested separately using SQL Server.



\## Learning Outcomes



\- Practical implementation of connected and disconnected ADO.NET architecture.

\- Secure and efficient database operations.

\- REST API development and testing.

\- Transaction management and database consistency.

\- Application performance optimization through caching.

\- Repository pattern and dependency injection.



\## Conclusion



This project demonstrates a reusable data access layer that combines ADO.NET, REST API development, transaction management, and caching to deliver an efficient inventory management service.



Developed as an academic assignment.

