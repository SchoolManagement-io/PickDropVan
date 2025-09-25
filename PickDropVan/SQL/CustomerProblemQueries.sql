-- CustomerProblemQueries.sql
-- SQL queries for managing customer problems in the CustomerMain section

-- 1. Insert a new customer problem
INSERT INTO CustomerProblems (
    CustomerId, 
    CustomerName, 
    CustomerEmail, 
    CustomerPhone, 
    VehicleMakeModel, 
    VehiclePlateNumber, 
    ProblemDescription,
    LocationLatitude,
    LocationLongitude,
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
    @LocationLatitude,
    @LocationLongitude,
    'Pending', 
    NOW()
);

-- 2. Get problem by ID
SELECT 
    p.*,
    c.Email AS CustomerEmail,
    c.PhoneNumber AS CustomerPhone
FROM 
    CustomerProblems p
JOIN 
    Customers c ON p.CustomerId = c.CustomerId
WHERE 
    p.ProblemId = @ProblemId;

-- 3. Get all problems for a customer
SELECT 
    p.*,
    m.FirstName AS MechanicFirstName,
    m.LastName AS MechanicLastName,
    m.PhoneNumber AS MechanicPhone
FROM 
    CustomerProblems p
LEFT JOIN 
    Mechanics m ON p.AssignedMechanicId = m.MechanicId
WHERE 
    p.CustomerId = @CustomerId
ORDER BY 
    p.CreatedAt DESC;

-- 4. Update problem status
UPDATE CustomerProblems
SET 
    Status = @Status,
    AssignedMechanicId = @MechanicId,
    AssignedMechanicName = @MechanicName,
    AssignedTime = CASE WHEN @Status = 'Assigned' THEN NOW() ELSE AssignedTime END,
    CompletedTime = CASE WHEN @Status = 'Completed' THEN NOW() ELSE CompletedTime END
WHERE 
    ProblemId = @ProblemId;

-- 5. Cancel a problem
UPDATE CustomerProblems
SET 
    Status = 'Cancelled'
WHERE 
    ProblemId = @ProblemId 
    AND CustomerId = @CustomerId
    AND Status IN ('Pending', 'Assigned');

-- 6. Get recent problems for a customer with status updates
SELECT 
    p.ProblemId,
    p.VehicleMakeModel,
    p.VehiclePlateNumber,
    p.ProblemDescription,
    p.Status,
    p.AssignedMechanicName,
    p.CreatedAt,
    p.AssignedTime,
    p.CompletedTime
FROM 
    CustomerProblems p
WHERE 
    p.CustomerId = @CustomerId
ORDER BY 
    p.CreatedAt DESC
LIMIT 5;

-- 7. Count problems by status for a customer
SELECT 
    Status,
    COUNT(*) AS Count
FROM 
    CustomerProblems
WHERE 
    CustomerId = @CustomerId
GROUP BY 
    Status;

-- 8. Find nearby mechanics for a problem
SELECT 
    m.MechanicId,
    m.FirstName,
    m.LastName,
    m.PhoneNumber,
    m.IsAvailable,
    m.Latitude,
    m.Longitude,
    g.GarageName,
    CalculateDistance(@CustomerLatitude, @CustomerLongitude, m.Latitude, m.Longitude) AS Distance
FROM 
    Mechanics m
JOIN
    Garages g ON m.GarageId = g.GarageId
WHERE 
    m.IsAvailable = 1
    AND CalculateDistance(@CustomerLatitude, @CustomerLongitude, m.Latitude, m.Longitude) <= @MaxDistance
ORDER BY 
    Distance ASC;

-- 9. Request emergency towing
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
    @ProblemDescription,
    @LocationLatitude,
    @LocationLongitude,
    TRUE,
    'Pending',
    NOW()
);

-- 10. Get towing request status
SELECT 
    t.*,
    g.GarageName,
    g.PhoneNumber AS GaragePhone
FROM 
    TowingRequests t
LEFT JOIN 
    Garages g ON t.AssignedGarageId = g.GarageId
WHERE 
    t.TowingRequestId = @RequestId
    AND t.CustomerId = @CustomerId; 