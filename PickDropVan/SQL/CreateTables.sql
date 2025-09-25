-- Create CustomerProblems table
CREATE TABLE IF NOT EXISTS CustomerProblems (
    ProblemId INT AUTO_INCREMENT PRIMARY KEY,
    CustomerId INT NOT NULL,
    CustomerName VARCHAR(100) NOT NULL,
    CustomerEmail VARCHAR(100) NOT NULL,
    CustomerPhone VARCHAR(20),
    VehicleMakeModel VARCHAR(100) NOT NULL,
    VehiclePlateNumber VARCHAR(20) NOT NULL,
    ProblemDescription TEXT NOT NULL,
    LocationLatitude DOUBLE NOT NULL,
    LocationLongitude DOUBLE NOT NULL,
    Status VARCHAR(50) NOT NULL DEFAULT 'Pending',
    AssignedMechanicId INT,
    AssignedMechanicName VARCHAR(100),
    AssignedTime DATETIME,
    CompletedTime DATETIME,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_customer_id (CustomerId),
    INDEX idx_status (Status),
    INDEX idx_mechanic_id (AssignedMechanicId)
);

-- Create Notifications table
CREATE TABLE IF NOT EXISTS Notifications (
    NotificationId INT AUTO_INCREMENT PRIMARY KEY,
    ProblemId INT NOT NULL,
    MechanicId INT NOT NULL,
    Status VARCHAR(50) NOT NULL DEFAULT 'Active',
    ExpiryTime DATETIME NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_problem_id (ProblemId),
    INDEX idx_mechanic_id (MechanicId),
    INDEX idx_status (Status),
    INDEX idx_expiry (ExpiryTime),
    CONSTRAINT fk_notification_problem FOREIGN KEY (ProblemId) 
        REFERENCES CustomerProblems(ProblemId) ON DELETE CASCADE,
    CONSTRAINT unique_problem_mechanic UNIQUE (ProblemId, MechanicId)
);

-- Create a spatial function to calculate distance between two points (in kilometers)
DELIMITER //
CREATE FUNCTION IF NOT EXISTS CalculateDistance(
    lat1 DOUBLE, 
    lon1 DOUBLE, 
    lat2 DOUBLE, 
    lon2 DOUBLE
) RETURNS DOUBLE DETERMINISTIC
BEGIN
    DECLARE R DOUBLE DEFAULT 6371; -- Radius of the earth in km
    DECLARE dLat DOUBLE;
    DECLARE dLon DOUBLE;
    DECLARE a DOUBLE;
    DECLARE c DOUBLE;
    DECLARE d DOUBLE;

    SET dLat = RADIANS(lat2 - lat1);
    SET dLon = RADIANS(lon2 - lon1);
    SET a = SIN(dLat/2) * SIN(dLat/2) + COS(RADIANS(lat1)) * COS(RADIANS(lat2)) * SIN(dLon/2) * SIN(dLon/2);
    SET c = 2 * ATAN2(SQRT(a), SQRT(1-a));
    SET d = R * c;

    RETURN d;
END//
DELIMITER ;

-- Create a stored procedure to find nearby mechanics
DELIMITER //
CREATE PROCEDURE IF NOT EXISTS FindNearbyMechanics(
    IN customerLatitude DOUBLE,
    IN customerLongitude DOUBLE,
    IN maxDistance DOUBLE -- in kilometers
)
BEGIN
    SELECT 
        m.MechanicId,
        m.FirstName,
        m.LastName,
        m.Email,
        m.Phone,
        m.Latitude,
        m.Longitude,
        CalculateDistance(customerLatitude, customerLongitude, m.Latitude, m.Longitude) AS Distance
    FROM 
        Mechanics m
    WHERE 
        m.IsAvailable = 1
        AND CalculateDistance(customerLatitude, customerLongitude, m.Latitude, m.Longitude) <= maxDistance
    ORDER BY 
        Distance ASC;
END//
DELIMITER ;

-- Create a stored procedure to create notifications for nearby mechanics
DELIMITER //
CREATE PROCEDURE IF NOT EXISTS CreateNotificationsForProblem(
    IN problemId INT,
    IN customerLatitude DOUBLE,
    IN customerLongitude DOUBLE,
    IN maxDistance DOUBLE, -- in kilometers
    IN expiryMinutes INT
)
BEGIN
    DECLARE mechanicId INT;
    DECLARE expiryTime DATETIME;
    
    -- Calculate expiry time
    SET expiryTime = DATE_ADD(NOW(), INTERVAL expiryMinutes MINUTE);
    
    -- Find nearby mechanics and create notifications
    INSERT INTO Notifications (ProblemId, MechanicId, Status, ExpiryTime)
    SELECT 
        problemId,
        m.MechanicId,
        'Active',
        expiryTime
    FROM 
        Mechanics m
    WHERE 
        m.IsAvailable = 1
        AND CalculateDistance(customerLatitude, customerLongitude, m.Latitude, m.Longitude) <= maxDistance
    ON DUPLICATE KEY UPDATE Status = 'Active', ExpiryTime = expiryTime;
END//
DELIMITER ;

-- Create a stored procedure to expire notifications
DELIMITER //
CREATE PROCEDURE IF NOT EXISTS ExpireNotifications()
BEGIN
    UPDATE Notifications
    SET Status = 'Expired'
    WHERE Status = 'Active' AND ExpiryTime < NOW();
END//
DELIMITER ; 