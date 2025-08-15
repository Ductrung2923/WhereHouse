-- Bảng Đối tác: Lưu trữ thông tin về các đối tác.
CREATE TABLE Partners (
    PartnerID INT PRIMARY KEY IDENTITY(1,1),       -- Mã định danh duy nhất của đối tác
    PartnerName NVARCHAR(255) NOT NULL,           -- Tên đối tác
    ContactName NVARCHAR(255),                    -- Tên người liên hệ
    Email NVARCHAR(255) UNIQUE NOT NULL,          -- Email (duy nhất)
    PhoneNumber NVARCHAR(20),                     -- Số điện thoại
    Address NVARCHAR(255)                         -- Địa chỉ
);

-- Bảng Kho: Lưu trữ thông tin về các kho hàng.
CREATE TABLE Warehouses (
    WarehouseID INT PRIMARY KEY IDENTITY(1,1),    -- Mã định danh duy nhất của kho
    WarehouseName NVARCHAR(255) NOT NULL,         -- Tên kho
    Address NVARCHAR(255)                         -- Địa chỉ kho
);

-- Bảng Tài khoản: Lưu trữ thông tin tài khoản người dùng.
CREATE TABLE Accounts (
    UserID INT PRIMARY KEY IDENTITY(1,1),          -- Mã định danh duy nhất của tài khoản
    Username NVARCHAR(255) UNIQUE NOT NULL,       -- Tên đăng nhập (duy nhất)
    PasswordHash NVARCHAR(255) NOT NULL,          -- Mật khẩu đã băm (hash)
    Email NVARCHAR(255) UNIQUE NOT NULL,          -- Email (duy nhất)
    PhoneNumber NVARCHAR(20),	
	IsPartner BIT NOT NULL DEFAULT 0,  -- Số điện thoại
	IsCenter BIT NOT NULL DEFAULT 0,
	PartnerID INT, 
	isActive BIT NOT NULL DEFAULT 0,              
    FOREIGN KEY (PartnerID) REFERENCES Partners(PartnerID),

);

-- Bảng Khu vực kho: Lưu trữ thông tin về các khu vực trong kho.
CREATE TABLE WarehouseZones (
    ZoneID INT PRIMARY KEY IDENTITY(1,1),        -- Mã định danh duy nhất của khu vực kho
    WarehouseID INT NOT NULL,                    -- ID kho chứa khu vực này
    ZoneName NVARCHAR(255) NOT NULL,             -- Tên khu vực kho
    KeeperID INT,                                -- ID thủ kho phụ trách khu vực này
    FOREIGN KEY (WarehouseID) REFERENCES Warehouses(WarehouseID),
    FOREIGN KEY (KeeperID) REFERENCES Accounts(UserID)
);

-- Bảng Sản phẩm: Lưu trữ thông tin về các sản phẩm.
CREATE TABLE Products (
    ProductID INT PRIMARY KEY IDENTITY(1,1),     -- Mã định danh duy nhất của sản phẩm
    ProductName NVARCHAR(255) NOT NULL,          -- Tên sản phẩm
    Description NVARCHAR(MAX),                   -- Mô tả sản phẩm
    Quantity INT NOT NULL,                       -- Số lượng sản phẩm
    UnitPrice DECIMAL(18,2) NOT NULL             -- Đơn giá sản phẩm
);
-- Bảng Đơn hàng: Lưu trữ thông tin về các đơn hàng nhập/xuất kho.
CREATE TABLE Orders (
    OrderID INT PRIMARY KEY IDENTITY(1,1),       -- Mã định danh duy nhất của đơn hàng
    PartnerID INT NOT NULL,                      -- ID đối tác tạo đơn hàng
    ZoneID INT,                             -- ID kho liên quan đến đơn hàng
    ProductID INT,                               -- ID sản phẩm
    OrderType NVARCHAR(50) NOT NULL CHECK (OrderType IN (N'Nhập kho', N'Xuất kho')), -- Loại đơn hàng (nhập hoặc xuất)
    OrderStatus NVARCHAR(50) NOT NULL CHECK (OrderStatus IN (N'Chờ phê duyệt', N'Đã phê duyệt', N'Đang xử lý', N'Hoàn thành', N'Đã hủy')), -- Trạng thái đơn hàng
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(), -- Thời gian tạo đơn hàng
    UpdatedAt DATETIME,                            -- Thời gian cập nhật đơn hàng (nếu có)
    FOREIGN KEY (PartnerID) REFERENCES Partners(PartnerID),
    FOREIGN KEY (ZoneID) REFERENCES WarehouseZones(ZoneID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

-- Bảng Tồn kho: Lưu trữ thông tin về số lượng sản phẩm tồn kho tại từng khu vực.
CREATE TABLE Inventory (
    InventoryID INT PRIMARY KEY IDENTITY(1,1),    -- Mã định danh duy nhất của bản ghi tồn kho
    ProductID INT NOT NULL,                       -- ID sản phẩm
    WarehouseZoneID INT NOT NULL,                 -- ID khu vực kho
    Quantity INT NOT NULL,                        -- Số lượng tồn kho
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID),
    FOREIGN KEY (WarehouseZoneID) REFERENCES WarehouseZones(ZoneID)
);


