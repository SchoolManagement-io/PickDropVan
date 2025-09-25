-- Customer Table
CREATE TABLE Customers (
    CustomerId INT AUTO_INCREMENT PRIMARY KEY,
    CustomerName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    PhoneNumber VARCHAR(20),
    Address VARCHAR(200),
    Latitude DOUBLE,
    Longitude DOUBLE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Garage Table
CREATE TABLE Garages (
    GarageId INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    GarageName VARCHAR(100) NOT NULL,
    Profile VARCHAR(50) NOT NULL,
    OffersTowing BOOLEAN DEFAULT FALSE,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    PhoneNumber VARCHAR(20),
    Address VARCHAR(200) NOT NULL,
    Latitude DOUBLE,
    Longitude DOUBLE,
    IsActive BOOLEAN DEFAULT TRUE,
    Description VARCHAR(500),
    Rating DOUBLE,
    RatingCount INT,
    OpeningHours VARCHAR(200),
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Mechanic Table
CREATE TABLE Mechanics (
    MechanicId INT AUTO_INCREMENT PRIMARY KEY,
    GarageId INT,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PhoneNumber VARCHAR(20),
    IsAvailable BOOLEAN DEFAULT TRUE,
    Latitude DOUBLE,
    Longitude DOUBLE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (GarageId) REFERENCES Garages(GarageId)
);

-- Customer Problems Table
CREATE TABLE CustomerProblems (
    ProblemId INT AUTO_INCREMENT PRIMARY KEY,
    CustomerId INT NOT NULL,
    CustomerName VARCHAR(100) NOT NULL,
    CustomerEmail VARCHAR(100) NOT NULL,
    CustomerPhone VARCHAR(20),
    VehicleMakeModel VARCHAR(100) NOT NULL,
    VehiclePlateNumber VARCHAR(20) NOT NULL,
    ProblemDescription TEXT NOT NULL,
    LocationLatitude DOUBLE,
    LocationLongitude DOUBLE,
    Status VARCHAR(20) DEFAULT 'Pending',
    AssignedMechanicId INT,
    AssignedMechanicName VARCHAR(100),
    AssignedTime DATETIME,
    CompletedTime DATETIME,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    FOREIGN KEY (AssignedMechanicId) REFERENCES Mechanics(MechanicId)
);

-- Towing Requests Table
CREATE TABLE TowingRequests (
    TowingRequestId INT AUTO_INCREMENT PRIMARY KEY,
    CustomerId INT NOT NULL,
    GarageId INT,
    CustomerName VARCHAR(100) NOT NULL,
    CustomerEmail VARCHAR(100) NOT NULL,
    CustomerPhone VARCHAR(20),
    VehicleInfo VARCHAR(200) NOT NULL,
    ProblemDescription TEXT NOT NULL,
    LocationLatitude DOUBLE NOT NULL,
    LocationLongitude DOUBLE NOT NULL,
    IsEmergency BOOLEAN DEFAULT FALSE,
    Status VARCHAR(50) DEFAULT 'Pending',
    AssignedGarageId INT,
    AssignedGarageName VARCHAR(100),
    AssignedTime DATETIME,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    FOREIGN KEY (GarageId) REFERENCES Garages(GarageId)
);

-- Form Submission Query
-- This is the query that is used when the customer submits a problem through the form
-- Actual variables used in CustomerMain.cshtml.cs OnPostSubmitProblem method:
-- @CustomerId, @CustomerName, @CustomerEmail, @CustomerPhone, @VehicleMakeModel, @VehiclePlateNumber, @ProblemDescription
INSERT INTO CustomerProblems (
    CustomerId, 
    CustomerName, 
    CustomerEmail, 
    CustomerPhone, 
    VehicleMakeModel, 
    VehiclePlateNumber, 
    ProblemDescription, 
    Status, 
    CreatedAt
) VALUES (
    @CustomerId, 
    @CustomerName, 
    @CustomerEmail, 
    @CustomerPhone, 
    @VehicleMakeModel, 
    @VehiclePlateNumber, 
    @ProblemDescription, 
    'Pending', 
    NOW()
);

-- Emergency Towing Request Query
-- This is the query that is used when the customer submits an emergency towing request
-- Variables used in TowingController.cs RequestEmergencyTowing method:
-- @CustomerId, @CustomerName, @CustomerEmail, @CustomerPhone, @VehicleInfo, @LocationLatitude, @LocationLongitude
INSERT INTO TowingRequests (
    CustomerId,
    CustomerName,
    CustomerEmail,
    CustomerPhone,
    VehicleInfo,
    ProblemDescription,
    LocationLatitude,
    LocationLongitude,
    IsEmergency,
    Status,
    CreatedAt
) VALUES (
    @CustomerId,
    @CustomerName,
    @CustomerEmail,
    @CustomerPhone,
    @VehicleInfo,
    'Emergency Towing Request',
    @LocationLatitude,
    @LocationLongitude,
    TRUE,
    'Pending',
    NOW()
); 