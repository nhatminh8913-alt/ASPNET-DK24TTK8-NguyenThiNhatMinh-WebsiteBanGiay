-- Chạy trên bản sao đã khôi phục dưới tên sneakers_store. Xem README.
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() <> N'sneakers_store'
    THROW 50000, N'Chọn cơ sở dữ liệu sneakers_store trước khi chạy.', 1;

BEGIN TRY
    BEGIN TRANSACTION;
    IF COL_LENGTH(N'dbo.Users', N'UserId') IS NULL
       OR COL_LENGTH(N'dbo.orders', N'checkout_token') IS NOT NULL
        THROW 50001, N'Cần bản sao sử dụng lược đồ WebsiteBanGiay cũ.', 1;

    DROP INDEX [IX_Orders_UserId_CheckoutToken] ON [dbo].[Orders];
    DROP INDEX [IX_Users_ResetToken] ON [dbo].[Users];
    ALTER TABLE [dbo].[Users] DROP CONSTRAINT [CK_Users_Role];
    ALTER TABLE [dbo].[Products] DROP CONSTRAINT [CK_Products_Price];
    ALTER TABLE [dbo].[Products] DROP CONSTRAINT [CK_Products_SalePrice];
    ALTER TABLE [dbo].[Orders] DROP CONSTRAINT [CK_Orders_PaymentMethod];
    ALTER TABLE [dbo].[Orders] DROP CONSTRAINT [CK_Orders_Status];
    ALTER TABLE [dbo].[Orders] DROP CONSTRAINT [CK_Orders_TotalAmount];
    ALTER TABLE [dbo].[ProductSizes] DROP CONSTRAINT [CK_ProductSizes_Size];
    ALTER TABLE [dbo].[ProductSizes] DROP CONSTRAINT [CK_ProductSizes_Stock];
    ALTER TABLE [dbo].[OrderDetails] DROP CONSTRAINT [CK_OrderDetails_Quantity];

    EXEC sys.sp_rename N'dbo.Categories', N'categories', N'OBJECT';
    EXEC sys.sp_rename N'dbo.Users', N'users', N'OBJECT';
    EXEC sys.sp_rename N'dbo.Products', N'products', N'OBJECT';
    EXEC sys.sp_rename N'dbo.Orders', N'orders', N'OBJECT';
    EXEC sys.sp_rename N'dbo.ProductSizes', N'product_sizes', N'OBJECT';
    EXEC sys.sp_rename N'dbo.OrderDetails', N'order_details', N'OBJECT';

    EXEC sys.sp_rename N'dbo.categories.CategoryId', N'category_id', N'COLUMN';
    EXEC sys.sp_rename N'dbo.categories.CategoryName', N'category_name', N'COLUMN';
    EXEC sys.sp_rename N'dbo.categories.Description', N'description', N'COLUMN';
    EXEC sys.sp_rename N'dbo.categories.IsActive', N'is_active', N'COLUMN';
    EXEC sys.sp_rename N'dbo.users.UserId', N'user_id', N'COLUMN';
    EXEC sys.sp_rename N'dbo.users.FullName', N'full_name', N'COLUMN';
    EXEC sys.sp_rename N'dbo.users.Email', N'email', N'COLUMN';
    EXEC sys.sp_rename N'dbo.users.PasswordHash', N'password_hash', N'COLUMN';
    EXEC sys.sp_rename N'dbo.users.Phone', N'phone', N'COLUMN';
    EXEC sys.sp_rename N'dbo.users.Address', N'address', N'COLUMN';
    EXEC sys.sp_rename N'dbo.users.Role', N'role', N'COLUMN';
    EXEC sys.sp_rename N'dbo.users.IsActive', N'is_active', N'COLUMN';
    EXEC sys.sp_rename N'dbo.users.ResetToken', N'reset_token', N'COLUMN';
    EXEC sys.sp_rename N'dbo.users.ResetTokenExpiry', N'reset_token_expiry', N'COLUMN';
    EXEC sys.sp_rename N'dbo.users.CreatedAt', N'created_at', N'COLUMN';
    EXEC sys.sp_rename N'dbo.products.ProductId', N'product_id', N'COLUMN';
    EXEC sys.sp_rename N'dbo.products.CategoryId', N'category_id', N'COLUMN';
    EXEC sys.sp_rename N'dbo.products.ProductName', N'product_name', N'COLUMN';
    EXEC sys.sp_rename N'dbo.products.Brand', N'brand', N'COLUMN';
    EXEC sys.sp_rename N'dbo.products.Description', N'description', N'COLUMN';
    EXEC sys.sp_rename N'dbo.products.Price', N'price', N'COLUMN';
    EXEC sys.sp_rename N'dbo.products.SalePrice', N'sale_price', N'COLUMN';
    EXEC sys.sp_rename N'dbo.products.ImageUrl', N'image_url', N'COLUMN';
    EXEC sys.sp_rename N'dbo.products.IsActive', N'is_active', N'COLUMN';
    EXEC sys.sp_rename N'dbo.products.CreatedAt', N'created_at', N'COLUMN';
    EXEC sys.sp_rename N'dbo.orders.OrderId', N'order_id', N'COLUMN';
    EXEC sys.sp_rename N'dbo.orders.UserId', N'user_id', N'COLUMN';
    EXEC sys.sp_rename N'dbo.orders.OrderDate', N'order_date', N'COLUMN';
    EXEC sys.sp_rename N'dbo.orders.ReceiverName', N'receiver_name', N'COLUMN';
    EXEC sys.sp_rename N'dbo.orders.ReceiverPhone', N'receiver_phone', N'COLUMN';
    EXEC sys.sp_rename N'dbo.orders.ShippingAddress', N'shipping_address', N'COLUMN';
    EXEC sys.sp_rename N'dbo.orders.Note', N'note', N'COLUMN';
    EXEC sys.sp_rename N'dbo.orders.PaymentMethod', N'payment_method', N'COLUMN';
    EXEC sys.sp_rename N'dbo.orders.TotalAmount', N'total_amount', N'COLUMN';
    EXEC sys.sp_rename N'dbo.orders.Status', N'status', N'COLUMN';
    EXEC sys.sp_rename N'dbo.orders.CheckoutToken', N'checkout_token', N'COLUMN';
    EXEC sys.sp_rename N'dbo.product_sizes.ProductSizeId', N'product_size_id', N'COLUMN';
    EXEC sys.sp_rename N'dbo.product_sizes.ProductId', N'product_id', N'COLUMN';
    EXEC sys.sp_rename N'dbo.product_sizes.Size', N'size', N'COLUMN';
    EXEC sys.sp_rename N'dbo.product_sizes.Stock', N'stock', N'COLUMN';
    EXEC sys.sp_rename N'dbo.order_details.OrderDetailId', N'order_detail_id', N'COLUMN';
    EXEC sys.sp_rename N'dbo.order_details.OrderId', N'order_id', N'COLUMN';
    EXEC sys.sp_rename N'dbo.order_details.ProductId', N'product_id', N'COLUMN';
    EXEC sys.sp_rename N'dbo.order_details.Size', N'size', N'COLUMN';
    EXEC sys.sp_rename N'dbo.order_details.Quantity', N'quantity', N'COLUMN';
    EXEC sys.sp_rename N'dbo.order_details.UnitPrice', N'unit_price', N'COLUMN';

    EXEC sys.sp_rename N'dbo.PK_Categories', N'pk_categories', N'OBJECT';
    EXEC sys.sp_rename N'dbo.PK_Users', N'pk_users', N'OBJECT';
    EXEC sys.sp_rename N'dbo.PK_Products', N'pk_products', N'OBJECT';
    EXEC sys.sp_rename N'dbo.FK_Products_Categories_CategoryId', N'fk_products_categories_category_id', N'OBJECT';
    EXEC sys.sp_rename N'dbo.PK_Orders', N'pk_orders', N'OBJECT';
    EXEC sys.sp_rename N'dbo.FK_Orders_Users_UserId', N'fk_orders_users_user_id', N'OBJECT';
    EXEC sys.sp_rename N'dbo.PK_ProductSizes', N'pk_product_sizes', N'OBJECT';
    EXEC sys.sp_rename N'dbo.FK_ProductSizes_Products_ProductId', N'fk_product_sizes_products_product_id', N'OBJECT';
    EXEC sys.sp_rename N'dbo.PK_OrderDetails', N'pk_order_details', N'OBJECT';
    EXEC sys.sp_rename N'dbo.FK_OrderDetails_Orders_OrderId', N'fk_order_details_orders_order_id', N'OBJECT';
    EXEC sys.sp_rename N'dbo.FK_OrderDetails_Products_ProductId', N'fk_order_details_products_product_id', N'OBJECT';
    EXEC sys.sp_rename N'dbo.categories.IX_Categories_CategoryName', N'ix_categories_category_name', N'INDEX';
    EXEC sys.sp_rename N'dbo.order_details.IX_OrderDetails_OrderId', N'ix_order_details_order_id', N'INDEX';
    EXEC sys.sp_rename N'dbo.order_details.IX_OrderDetails_ProductId', N'ix_order_details_product_id', N'INDEX';
    EXEC sys.sp_rename N'dbo.orders.IX_Orders_Status', N'ix_orders_status', N'INDEX';
    EXEC sys.sp_rename N'dbo.products.IX_Products_CategoryId', N'ix_products_category_id', N'INDEX';
    EXEC sys.sp_rename N'dbo.product_sizes.IX_ProductSizes_ProductId_Size', N'ix_product_sizes_product_id_size', N'INDEX';
    EXEC sys.sp_rename N'dbo.users.IX_Users_Email', N'ix_users_email', N'INDEX';

    -- Biên dịch các câu lệnh này sau khi các cột đã có tên mới.
    EXEC(N'ALTER TABLE [dbo].[users] WITH CHECK ADD CONSTRAINT [ck_users_role] CHECK ([role] IN (''Admin'',''Customer''));');
    EXEC(N'ALTER TABLE [dbo].[products] WITH CHECK ADD CONSTRAINT [ck_products_price] CHECK ([price] > 0);');
    EXEC(N'ALTER TABLE [dbo].[products] WITH CHECK ADD CONSTRAINT [ck_products_sale_price] CHECK ([sale_price] IS NULL OR ([sale_price] > 0 AND [sale_price] < [price]));');
    EXEC(N'ALTER TABLE [dbo].[orders] WITH CHECK ADD CONSTRAINT [ck_orders_payment_method] CHECK ([payment_method] IN (''COD'',''BankTransfer''));');
    EXEC(N'ALTER TABLE [dbo].[orders] WITH CHECK ADD CONSTRAINT [ck_orders_status] CHECK ([status] IN (''Pending'',''Shipping'',''Completed'',''Cancelled''));');
    EXEC(N'ALTER TABLE [dbo].[orders] WITH CHECK ADD CONSTRAINT [ck_orders_total_amount] CHECK ([total_amount] >= 0);');
    EXEC(N'ALTER TABLE [dbo].[product_sizes] WITH CHECK ADD CONSTRAINT [ck_product_sizes_size] CHECK ([size] BETWEEN 30 AND 50);');
    EXEC(N'ALTER TABLE [dbo].[product_sizes] WITH CHECK ADD CONSTRAINT [ck_product_sizes_stock] CHECK ([stock] >= 0);');
    EXEC(N'ALTER TABLE [dbo].[order_details] WITH CHECK ADD CONSTRAINT [ck_order_details_quantity] CHECK ([quantity] > 0);');
    EXEC(N'CREATE UNIQUE INDEX [ix_orders_user_id_checkout_token] ON [dbo].[orders] ([user_id], [checkout_token]) WHERE [checkout_token] IS NOT NULL;');
    EXEC(N'CREATE UNIQUE INDEX [ix_users_reset_token] ON [dbo].[users] ([reset_token]) WHERE [reset_token] IS NOT NULL;');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
