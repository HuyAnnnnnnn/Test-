using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FactoryManagementApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialBaseline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "Categories",
            //    columns: table => new
            //    {
            //        CategoryID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CategoryName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
            //        Description = table.Column<string>(type: "ntext", nullable: true),
            //        Picture = table.Column<byte[]>(type: "image", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Categories", x => x.CategoryID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Customers",
            //    columns: table => new
            //    {
            //        CustomerID = table.Column<string>(type: "nchar(5)", fixedLength: true, maxLength: 5, nullable: false),
            //        CompanyName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
            //        ContactName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
            //        ContactTitle = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
            //        Address = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
            //        City = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
            //        Region = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
            //        PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
            //        Country = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
            //        Phone = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
            //        Fax = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Customers", x => x.CustomerID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Employees",
            //    columns: table => new
            //    {
            //        EmployeeID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        LastName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
            //        FirstName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
            //        Title = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
            //        TitleOfCourtesy = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
            //        BirthDate = table.Column<DateTime>(type: "datetime", nullable: true),
            //        HireDate = table.Column<DateTime>(type: "datetime", nullable: true),
            //        Address = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
            //        City = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
            //        Region = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
            //        PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
            //        Country = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
            //        HomePhone = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
            //        Extension = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
            //        Photo = table.Column<byte[]>(type: "image", nullable: true),
            //        Notes = table.Column<string>(type: "ntext", nullable: true),
            //        ReportsTo = table.Column<int>(type: "int", nullable: true),
            //        PhotoPath = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Employees", x => x.EmployeeID);
            //        table.ForeignKey(
            //            name: "FK_Employees_Employees",
            //            column: x => x.ReportsTo,
            //            principalTable: "Employees",
            //            principalColumn: "EmployeeID");
            //    });

            //migrationBuilder.CreateTable(
            //    name: "InventoryLogs",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        ProductId = table.Column<int>(type: "int", nullable: false),
            //        OldStock = table.Column<int>(type: "int", nullable: false),
            //        NewStock = table.Column<int>(type: "int", nullable: false),
            //        Changer = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_InventoryLogs", x => x.Id);
            //    });

            migrationBuilder.CreateTable(
                name: "Materials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materials", x => x.Id);
                });

            //migrationBuilder.CreateTable(
            //    name: "Shippers",
            //    columns: table => new
            //    {
            //        ShipperID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CompanyName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
            //        Phone = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Shippers", x => x.ShipperID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Suppliers",
            //    columns: table => new
            //    {
            //        SupplierID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CompanyName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
            //        ContactName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
            //        ContactTitle = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
            //        Address = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
            //        City = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
            //        Region = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
            //        PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
            //        Country = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
            //        Phone = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
            //        Fax = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
            //        HomePage = table.Column<string>(type: "ntext", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Suppliers", x => x.SupplierID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Orders",
            //    columns: table => new
            //    {
            //        OrderID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CustomerID = table.Column<string>(type: "nchar(5)", fixedLength: true, maxLength: 5, nullable: true),
            //        EmployeeID = table.Column<int>(type: "int", nullable: true),
            //        OrderDate = table.Column<DateTime>(type: "datetime", nullable: true),
            //        RequiredDate = table.Column<DateTime>(type: "datetime", nullable: true),
            //        ShippedDate = table.Column<DateTime>(type: "datetime", nullable: true),
            //        ShipVia = table.Column<int>(type: "int", nullable: true),
            //        Freight = table.Column<decimal>(type: "money", nullable: true, defaultValue: 0m),
            //        ShipName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
            //        ShipAddress = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
            //        ShipCity = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
            //        ShipRegion = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
            //        ShipPostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
            //        ShipCountry = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Orders", x => x.OrderID);
            //        table.ForeignKey(
            //            name: "FK_Orders_Customers",
            //            column: x => x.CustomerID,
            //            principalTable: "Customers",
            //            principalColumn: "CustomerID");
            //        table.ForeignKey(
            //            name: "FK_Orders_Employees",
            //            column: x => x.EmployeeID,
            //            principalTable: "Employees",
            //            principalColumn: "EmployeeID");
            //        table.ForeignKey(
            //            name: "FK_Orders_Shippers",
            //            column: x => x.ShipVia,
            //            principalTable: "Shippers",
            //            principalColumn: "ShipperID");
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Products",
            //    columns: table => new
            //    {
            //        ProductID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        ProductName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
            //        SupplierID = table.Column<int>(type: "int", nullable: true),
            //        CategoryID = table.Column<int>(type: "int", nullable: true),
            //        QuantityPerUnit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
            //        UnitPrice = table.Column<decimal>(type: "money", nullable: true, defaultValue: 0m),
            //        UnitsInStock = table.Column<short>(type: "smallint", nullable: true, defaultValue: (short)0),
            //        UnitsOnOrder = table.Column<short>(type: "smallint", nullable: true, defaultValue: (short)0),
            //        ReorderLevel = table.Column<short>(type: "smallint", nullable: true, defaultValue: (short)0),
            //        Discontinued = table.Column<bool>(type: "bit", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Products", x => x.ProductID);
            //        table.ForeignKey(
            //            name: "FK_Products_Categories",
            //            column: x => x.CategoryID,
            //            principalTable: "Categories",
            //            principalColumn: "CategoryID");
            //        table.ForeignKey(
            //            name: "FK_Products_Suppliers",
            //            column: x => x.SupplierID,
            //            principalTable: "Suppliers",
            //            principalColumn: "SupplierID");
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Order Details",
            //    columns: table => new
            //    {
            //        OrderID = table.Column<int>(type: "int", nullable: false),
            //        ProductID = table.Column<int>(type: "int", nullable: false),
            //        UnitPrice = table.Column<decimal>(type: "money", nullable: false),
            //        Quantity = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
            //        Discount = table.Column<float>(type: "real", nullable: false),
            //        Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Order_Details", x => new { x.OrderID, x.ProductID });
            //        table.ForeignKey(
            //            name: "FK_OrderDetails_Orders",
            //            column: x => x.OrderID,
            //            principalTable: "Orders",
            //            principalColumn: "OrderID");
            //        table.ForeignKey(
            //            name: "FK_OrderDetails_Products",
            //            column: x => x.ProductID,
            //            principalTable: "Products",
            //            principalColumn: "ProductID");
            //    });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ReportsTo",
                table: "Employees",
                column: "ReportsTo");

            migrationBuilder.CreateIndex(
                name: "IX_Order Details_ProductID",
                table: "Order Details",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerID",
                table: "Orders",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_EmployeeID",
                table: "Orders",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ShipVia",
                table: "Orders",
                column: "ShipVia");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryID",
                table: "Products",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SupplierID",
                table: "Products",
                column: "SupplierID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryLogs");

            migrationBuilder.DropTable(
                name: "Materials");

            migrationBuilder.DropTable(
                name: "Order Details");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Shippers");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Suppliers");
        }
    }
}
