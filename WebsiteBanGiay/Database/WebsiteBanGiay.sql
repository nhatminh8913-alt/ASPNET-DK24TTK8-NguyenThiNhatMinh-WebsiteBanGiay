-- Khởi tạo cơ sở dữ liệu sneakers_store trên SQL Server. Chạy một lần trên cơ sở dữ liệu mới.
-- Tài khoản Admin được tạo từ cấu hình của ứng dụng khi khởi động.
IF DB_ID(N'sneakers_store') IS NULL
    EXEC(N'CREATE DATABASE [sneakers_store]');
GO
USE [sneakers_store];
GO
CREATE TABLE [categories] (
    [category_id] int NOT NULL IDENTITY,
    [category_name] nvarchar(100) NOT NULL,
    [description] nvarchar(255) NULL,
    [is_active] bit NOT NULL,
    CONSTRAINT [pk_categories] PRIMARY KEY ([category_id])
);
GO


CREATE TABLE [users] (
    [user_id] int NOT NULL IDENTITY,
    [full_name] nvarchar(100) NOT NULL,
    [email] nvarchar(150) NOT NULL,
    [password_hash] nvarchar(255) NOT NULL,
    [phone] varchar(15) NOT NULL,
    [address] nvarchar(255) NULL,
    [role] nvarchar(20) NOT NULL,
    [is_active] bit NOT NULL,
    [reset_token] nvarchar(100) NULL,
    [reset_token_expiry] datetime2 NULL,
    [created_at] datetime2 NOT NULL,
    CONSTRAINT [pk_users] PRIMARY KEY ([user_id]),
    CONSTRAINT [ck_users_role] CHECK ([role] IN ('Admin','Customer'))
);
GO


CREATE TABLE [products] (
    [product_id] int NOT NULL IDENTITY,
    [category_id] int NOT NULL,
    [product_name] nvarchar(200) NOT NULL,
    [brand] nvarchar(100) NULL,
    [description] nvarchar(max) NULL,
    [price] decimal(18,0) NOT NULL,
    [sale_price] decimal(18,0) NULL,
    [image_url] nvarchar(255) NULL,
    [is_active] bit NOT NULL,
    [created_at] datetime2 NOT NULL,
    CONSTRAINT [pk_products] PRIMARY KEY ([product_id]),
    CONSTRAINT [ck_products_price] CHECK ([price] > 0),
    CONSTRAINT [ck_products_sale_price] CHECK ([sale_price] IS NULL OR ([sale_price] > 0 AND [sale_price] < [price])),
    CONSTRAINT [fk_products_categories_category_id] FOREIGN KEY ([category_id]) REFERENCES [categories] ([category_id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [orders] (
    [order_id] int NOT NULL IDENTITY,
    [user_id] int NOT NULL,
    [order_date] datetime2 NOT NULL,
    [receiver_name] nvarchar(100) NOT NULL,
    [receiver_phone] varchar(15) NOT NULL,
    [shipping_address] nvarchar(255) NOT NULL,
    [note] nvarchar(500) NULL,
    [payment_method] nvarchar(20) NOT NULL,
    [total_amount] decimal(18,0) NOT NULL,
    [status] nvarchar(20) NOT NULL,
    [checkout_token] uniqueidentifier NULL,
    CONSTRAINT [pk_orders] PRIMARY KEY ([order_id]),
    CONSTRAINT [ck_orders_payment_method] CHECK ([payment_method] IN ('COD','BankTransfer')),
    CONSTRAINT [ck_orders_status] CHECK ([status] IN ('Pending','Shipping','Completed','Cancelled')),
    CONSTRAINT [ck_orders_total_amount] CHECK ([total_amount] >= 0),
    CONSTRAINT [fk_orders_users_user_id] FOREIGN KEY ([user_id]) REFERENCES [users] ([user_id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [product_sizes] (
    [product_size_id] int NOT NULL IDENTITY,
    [product_id] int NOT NULL,
    [size] int NOT NULL,
    [stock] int NOT NULL,
    CONSTRAINT [pk_product_sizes] PRIMARY KEY ([product_size_id]),
    CONSTRAINT [ck_product_sizes_size] CHECK ([size] BETWEEN 30 AND 50),
    CONSTRAINT [ck_product_sizes_stock] CHECK ([stock] >= 0),
    CONSTRAINT [fk_product_sizes_products_product_id] FOREIGN KEY ([product_id]) REFERENCES [products] ([product_id]) ON DELETE CASCADE
);
GO


CREATE TABLE [order_details] (
    [order_detail_id] int NOT NULL IDENTITY,
    [order_id] int NOT NULL,
    [product_id] int NOT NULL,
    [size] int NOT NULL,
    [quantity] int NOT NULL,
    [unit_price] decimal(18,0) NOT NULL,
    CONSTRAINT [pk_order_details] PRIMARY KEY ([order_detail_id]),
    CONSTRAINT [ck_order_details_quantity] CHECK ([quantity] > 0),
    CONSTRAINT [fk_order_details_orders_order_id] FOREIGN KEY ([order_id]) REFERENCES [orders] ([order_id]) ON DELETE CASCADE,
    CONSTRAINT [fk_order_details_products_product_id] FOREIGN KEY ([product_id]) REFERENCES [products] ([product_id]) ON DELETE NO ACTION
);
GO


CREATE UNIQUE INDEX [ix_categories_category_name] ON [categories] ([category_name]);
GO


CREATE INDEX [ix_order_details_order_id] ON [order_details] ([order_id]);
GO


CREATE INDEX [ix_order_details_product_id] ON [order_details] ([product_id]);
GO


CREATE INDEX [ix_orders_status] ON [orders] ([status]);
GO


CREATE UNIQUE INDEX [ix_orders_user_id_checkout_token] ON [orders] ([user_id], [checkout_token]) WHERE [checkout_token] IS NOT NULL;
GO


CREATE INDEX [ix_products_category_id] ON [products] ([category_id]);
GO


CREATE UNIQUE INDEX [ix_product_sizes_product_id_size] ON [product_sizes] ([product_id], [size]);
GO


CREATE UNIQUE INDEX [ix_users_email] ON [users] ([email]);
GO


CREATE UNIQUE INDEX [ix_users_reset_token] ON [users] ([reset_token]) WHERE [reset_token] IS NOT NULL;
GO



-- Danh mục, sản phẩm và tồn kho mẫu
BEGIN TRANSACTION;
SET IDENTITY_INSERT [categories] ON;
INSERT [categories] ([category_id], [category_name], [description], [is_active]) VALUES (1, N'Giày thể thao', N'Chạy bộ và vận động', 1);
INSERT [categories] ([category_id], [category_name], [description], [is_active]) VALUES (2, N'Giày sneaker', N'Phong cách hằng ngày', 1);
INSERT [categories] ([category_id], [category_name], [description], [is_active]) VALUES (3, N'Giày da', N'Lịch lãm đến công sở', 1);
INSERT [categories] ([category_id], [category_name], [description], [is_active]) VALUES (4, N'Sandal', N'Thoáng nhẹ cho ngày hè', 1);
SET IDENTITY_INSERT [categories] OFF;
SET IDENTITY_INSERT [products] ON;
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (1, 1, N'Sprint Runner', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 990000, 749000, N'/images/products/catalog/sprint-runner.jpg', 1, DATEADD(second, 1, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (2, 1, N'Motion Knit', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 899000, NULL, N'/images/products/catalog/motion-knit.jpg', 1, DATEADD(second, 2, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (3, 2, N'Street Court', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 1190000, 949000, N'/images/products/catalog/street-court.jpg', 1, DATEADD(second, 3, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (4, 2, N'Metro Low', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 799000, NULL, N'/images/products/catalog/metro-low.jpg', 1, DATEADD(second, 4, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (5, 1, N'Velocity Air', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 1490000, 1190000, N'/images/products/catalog/velocity-air.jpg', 1, DATEADD(second, 5, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (6, 2, N'Studio Classic', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 1049000, NULL, N'/images/products/catalog/studio-classic.jpg', 1, DATEADD(second, 6, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (7, 1, N'Pace Flex', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 749000, NULL, N'/images/products/catalog/pace-flex.jpg', 1, DATEADD(second, 7, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (8, 2, N'Everyday Move', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 999000, 849000, N'/images/products/catalog/everyday-move.jpg', 1, DATEADD(second, 8, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (9, 1, N'Road Trainer', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 1299000, NULL, N'/images/products/catalog/road-trainer.jpg', 1, DATEADD(second, 9, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (10, 2, N'Urban Layer', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 1149000, NULL, N'/images/products/catalog/urban-layer.jpg', 1, DATEADD(second, 10, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (11, 1, N'Active Form', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 699000, NULL, N'/images/products/catalog/active-form.jpg', 1, DATEADD(second, 11, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (12, 1, N'Core Run', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 649000, 479000, N'/images/products/catalog/core-run.jpg', 1, DATEADD(second, 12, SYSUTCDATETIME()));
INSERT [products] ([product_id], [category_id], [product_name], [brand], [description], [price], [sale_price], [image_url], [is_active], [created_at]) VALUES (13, 2, N'City Walk', N'Sneakers', N'Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.', 949000, NULL, N'/images/products/catalog/city-walk.jpg', 1, DATEADD(second, 13, SYSUTCDATETIME()));
SET IDENTITY_INSERT [products] OFF;
INSERT [product_sizes] ([product_id], [size], [stock]) VALUES
    (1, 38, 7),
    (1, 39, 10),
    (1, 40, 12),
    (1, 41, 8),
    (1, 42, 6),
    (2, 38, 7),
    (2, 39, 10),
    (2, 40, 12),
    (2, 41, 8),
    (2, 42, 6),
    (3, 38, 7),
    (3, 39, 10),
    (3, 40, 12),
    (3, 41, 8),
    (3, 42, 6),
    (4, 38, 7),
    (4, 39, 10),
    (4, 40, 12),
    (4, 41, 8),
    (4, 42, 6),
    (5, 38, 7),
    (5, 39, 10),
    (5, 40, 12),
    (5, 41, 8),
    (5, 42, 6),
    (6, 38, 7),
    (6, 39, 10),
    (6, 40, 12),
    (6, 41, 8),
    (6, 42, 6),
    (7, 38, 7),
    (7, 39, 10),
    (7, 40, 12),
    (7, 41, 8),
    (7, 42, 6),
    (8, 38, 7),
    (8, 39, 10),
    (8, 40, 12),
    (8, 41, 8),
    (8, 42, 6),
    (9, 38, 7),
    (9, 39, 10),
    (9, 40, 12),
    (9, 41, 8),
    (9, 42, 6),
    (10, 38, 7),
    (10, 39, 10),
    (10, 40, 12),
    (10, 41, 8),
    (10, 42, 6),
    (11, 38, 7),
    (11, 39, 10),
    (11, 40, 12),
    (11, 41, 8),
    (11, 42, 6),
    (12, 38, 7),
    (12, 39, 10),
    (12, 40, 12),
    (12, 41, 8),
    (12, 42, 6),
    (13, 38, 7),
    (13, 39, 10),
    (13, 40, 12),
    (13, 41, 8),
    (13, 42, 6);
COMMIT;
GO
