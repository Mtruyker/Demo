-- Таблица "User" (Пользователи)
CREATE TABLE "User" (
    "ID" SERIAL PRIMARY KEY,
    "Role" TEXT NOT NULL,
    "FullName" TEXT NOT NULL,
    "Login" TEXT UNIQUE NOT NULL,
    "Password" TEXT NOT NULL
);

-- Таблица "Product" (Товар)
CREATE TABLE "Product" (
    "Article" TEXT PRIMARY KEY,
    "Name" TEXT NOT NULL,
    "Unit" TEXT NOT NULL,
    "Price" NUMERIC(10, 2) NOT NULL,
    "Supplier" TEXT NOT NULL,
    "Manufacturer" TEXT NOT NULL,
    "Category" TEXT NOT NULL,
    "Discount" INTEGER NOT NULL,
    "QuantityInStock" INTEGER NOT NULL,
    "Description" TEXT,
    "Photo" TEXT
);

-- Таблица "PickupPoint" (Пункты выдачи)
CREATE TABLE "PickupPoint" (
    "ID" SERIAL PRIMARY KEY,
    "Address" TEXT NOT NULL
);

-- Таблица "Order" (Заказ)
CREATE TABLE "Order" (
    "ID" SERIAL PRIMARY KEY,
    "Date" DATE NOT NULL,
    "DeliveryDate" DATE NOT NULL,
    "PickupPointID" INTEGER REFERENCES "PickupPoint"("ID"),
    "UserID" INTEGER REFERENCES "User"("ID"),
    "Code" TEXT NOT NULL,
    "Status" TEXT NOT NULL
);

-- Таблица "OrderProduct" (Состав заказа) - Связь многие-ко-многим между Order и Product
CREATE TABLE "OrderProduct" (
    "OrderID" INTEGER REFERENCES "Order"("ID"),
    "ProductArticle" TEXT REFERENCES "Product"("Article"),
    "Quantity" INTEGER NOT NULL,
    PRIMARY KEY ("OrderID", "ProductArticle")
);
