CREATE DATABASE UserRegistrationDb;
GO
USE UserRegistrationDb;
GO

CREATE TABLE States (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE Cities (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    StateId INT NOT NULL FOREIGN KEY REFERENCES States(Id)
);

CREATE TABLE Hobbies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(25) NOT NULL,
    Gender NVARCHAR(10) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Email NVARCHAR(100) NULL,
    Mobile NVARCHAR(20) NULL,
    Phone NVARCHAR(20) NULL,
    StateId INT NOT NULL FOREIGN KEY REFERENCES States(Id),
    CityId INT NOT NULL FOREIGN KEY REFERENCES Cities(Id),
    PhotoPath NVARCHAR(255) NULL,
    IsTermsAccepted BIT NOT NULL
);

CREATE TABLE UserHobbies (
    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id),
    HobbyId INT NOT NULL FOREIGN KEY REFERENCES Hobbies(Id),
    CONSTRAINT PK_UserHobbies PRIMARY KEY(UserId, HobbyId)
);

INSERT INTO States (Name) VALUES
('Andhra Pradesh'),
('Arunachal Pradesh'),
('Assam'),
('Bihar'),
('Chhattisgarh'),
('Goa'),
('Gujarat'),
('Haryana'),
('Himachal Pradesh'),
('Jharkhand'),
('Karnataka'),
('Kerala'),
('Madhya Pradesh'),
('Maharashtra'),
('Manipur'),
('Meghalaya'),
('Mizoram'),
('Nagaland'),
('Odisha'),
('Punjab'),
('Rajasthan'),
('Sikkim'),
('Tamil Nadu'),
('Telangana'),
('Tripura'),
('Uttar Pradesh'),
('Uttarakhand'),
('West Bengal'),
('Andaman and Nicobar Islands'),
('Chandigarh'),
('Dadra and Nagar Haveli and Daman and Diu'),
('Delhi'),
('Jammu and Kashmir'),
('Ladakh'),
('Lakshadweep'),
('Puducherry');

INSERT INTO Cities (Name, StateId) VALUES
('Visakhapatnam', (SELECT Id FROM States WHERE Name='Andhra Pradesh')),
('Vijayawada', (SELECT Id FROM States WHERE Name='Andhra Pradesh')),
('Guntur', (SELECT Id FROM States WHERE Name='Andhra Pradesh')),
('Tirupati', (SELECT Id FROM States WHERE Name='Andhra Pradesh')),
('Kakinada', (SELECT Id FROM States WHERE Name='Andhra Pradesh'));

INSERT INTO Cities (Name, StateId) VALUES
('Itanagar', (SELECT Id FROM States WHERE Name='Arunachal Pradesh')),
('Tawang', (SELECT Id FROM States WHERE Name='Arunachal Pradesh')),
('Pasighat', (SELECT Id FROM States WHERE Name='Arunachal Pradesh'));

INSERT INTO Cities (Name, StateId) VALUES
('Guwahati', (SELECT Id FROM States WHERE Name='Assam')),
('Dibrugarh', (SELECT Id FROM States WHERE Name='Assam')),
('Silchar', (SELECT Id FROM States WHERE Name='Assam'));

INSERT INTO Cities (Name, StateId) VALUES
('Patna', (SELECT Id FROM States WHERE Name='Bihar')),
('Gaya', (SELECT Id FROM States WHERE Name='Bihar')),
('Bhagalpur', (SELECT Id FROM States WHERE Name='Bihar'));

INSERT INTO Cities (Name, StateId) VALUES
('Raipur', (SELECT Id FROM States WHERE Name='Chhattisgarh')),
('Bhilai', (SELECT Id FROM States WHERE Name='Chhattisgarh')),
('Bilaspur', (SELECT Id FROM States WHERE Name='Chhattisgarh'));

INSERT INTO Cities (Name, StateId) VALUES
('Panaji', (SELECT Id FROM States WHERE Name='Goa')),
('Margao', (SELECT Id FROM States WHERE Name='Goa'));

INSERT INTO Cities (Name, StateId) VALUES
('Ahmedabad', (SELECT Id FROM States WHERE Name='Gujarat')),
('Surat', (SELECT Id FROM States WHERE Name='Gujarat')),
('Vadodara', (SELECT Id FROM States WHERE Name='Gujarat')),
('Rajkot', (SELECT Id FROM States WHERE Name='Gujarat'));

INSERT INTO Cities (Name, StateId) VALUES
('Gurugram', (SELECT Id FROM States WHERE Name='Haryana')),
('Faridabad', (SELECT Id FROM States WHERE Name='Haryana')),
('Panipat', (SELECT Id FROM States WHERE Name='Haryana'));

INSERT INTO Cities (Name, StateId) VALUES
('Shimla', (SELECT Id FROM States WHERE Name='Himachal Pradesh')),
('Solan', (SELECT Id FROM States WHERE Name='Himachal Pradesh')),
('Mandi', (SELECT Id FROM States WHERE Name='Himachal Pradesh'));

INSERT INTO Cities (Name, StateId) VALUES
('Ranchi', (SELECT Id FROM States WHERE Name='Jharkhand')),
('Jamshedpur', (SELECT Id FROM States WHERE Name='Jharkhand')),
('Dhanbad', (SELECT Id FROM States WHERE Name='Jharkhand'));

INSERT INTO Cities (Name, StateId) VALUES
('Bengaluru', (SELECT Id FROM States WHERE Name='Karnataka')),
('Mysuru', (SELECT Id FROM States WHERE Name='Karnataka')),
('Mangaluru', (SELECT Id FROM States WHERE Name='Karnataka'));

INSERT INTO Cities (Name, StateId) VALUES
('Kochi', (SELECT Id FROM States WHERE Name='Kerala')),
('Thiruvananthapuram', (SELECT Id FROM States WHERE Name='Kerala')),
('Kozhikode', (SELECT Id FROM States WHERE Name='Kerala'));

INSERT INTO Cities (Name, StateId) VALUES
('Indore', (SELECT Id FROM States WHERE Name='Madhya Pradesh')),
('Bhopal', (SELECT Id FROM States WHERE Name='Madhya Pradesh')),
('Gwalior', (SELECT Id FROM States WHERE Name='Madhya Pradesh'));

INSERT INTO Cities (Name, StateId) VALUES
('Mumbai', (SELECT Id FROM States WHERE Name='Maharashtra')),
('Pune', (SELECT Id FROM States WHERE Name='Maharashtra')),
('Nagpur', (SELECT Id FROM States WHERE Name='Maharashtra')),
('Nashik', (SELECT Id FROM States WHERE Name='Maharashtra'));

INSERT INTO Cities (Name, StateId) VALUES
('Imphal', (SELECT Id FROM States WHERE Name='Manipur'));

INSERT INTO Cities (Name, StateId) VALUES
('Shillong', (SELECT Id FROM States WHERE Name='Meghalaya'));

INSERT INTO Cities (Name, StateId) VALUES
('Aizawl', (SELECT Id FROM States WHERE Name='Mizoram'));

INSERT INTO Cities (Name, StateId) VALUES
('Kohima', (SELECT Id FROM States WHERE Name='Nagaland')),
('Dimapur', (SELECT Id FROM States WHERE Name='Nagaland'));

INSERT INTO Cities (Name, StateId) VALUES
('Bhubaneswar', (SELECT Id FROM States WHERE Name='Odisha')),
('Cuttack', (SELECT Id FROM States WHERE Name='Odisha')),
('Rourkela', (SELECT Id FROM States WHERE Name='Odisha'));

INSERT INTO Cities (Name, StateId) VALUES
('Amritsar', (SELECT Id FROM States WHERE Name='Punjab')),
('Ludhiana', (SELECT Id FROM States WHERE Name='Punjab')),
('Jalandhar', (SELECT Id FROM States WHERE Name='Punjab'));

INSERT INTO Cities (Name, StateId) VALUES
('Jaipur', (SELECT Id FROM States WHERE Name='Rajasthan')),
('Udaipur', (SELECT Id FROM States WHERE Name='Rajasthan')),
('Jodhpur', (SELECT Id FROM States WHERE Name='Rajasthan'));

INSERT INTO Cities (Name, StateId) VALUES
('Gangtok', (SELECT Id FROM States WHERE Name='Sikkim'));

INSERT INTO Cities (Name, StateId) VALUES
('Chennai', (SELECT Id FROM States WHERE Name='Tamil Nadu')),
('Coimbatore', (SELECT Id FROM States WHERE Name='Tamil Nadu')),
('Madurai', (SELECT Id FROM States WHERE Name='Tamil Nadu'));

INSERT INTO Cities (Name, StateId) VALUES
('Hyderabad', (SELECT Id FROM States WHERE Name='Telangana')),
('Warangal', (SELECT Id FROM States WHERE Name='Telangana'));

INSERT INTO Cities (Name, StateId) VALUES
('Agartala', (SELECT Id FROM States WHERE Name='Tripura'));

INSERT INTO Cities (Name, StateId) VALUES
('Lucknow', (SELECT Id FROM States WHERE Name='Uttar Pradesh')),
('Kanpur', (SELECT Id FROM States WHERE Name='Uttar Pradesh')),
('Noida', (SELECT Id FROM States WHERE Name='Uttar Pradesh')),
('Varanasi', (SELECT Id FROM States WHERE Name='Uttar Pradesh'));

INSERT INTO Cities (Name, StateId) VALUES
('Dehradun', (SELECT Id FROM States WHERE Name='Uttarakhand')),
('Haridwar', (SELECT Id FROM States WHERE Name='Uttarakhand'));

INSERT INTO Cities (Name, StateId) VALUES
('Kolkata', (SELECT Id FROM States WHERE Name='West Bengal')),
('Siliguri', (SELECT Id FROM States WHERE Name='West Bengal')),
('Howrah', (SELECT Id FROM States WHERE Name='West Bengal'));

INSERT INTO Cities (Name, StateId) VALUES
('Port Blair', (SELECT Id FROM States WHERE Name='Andaman and Nicobar Islands'));

INSERT INTO Cities (Name, StateId) VALUES
('Chandigarh', (SELECT Id FROM States WHERE Name='Chandigarh'));

INSERT INTO Cities (Name, StateId) VALUES
('Daman', (SELECT Id FROM States WHERE Name='Dadra and Nagar Haveli and Daman and Diu')),
('Silvassa', (SELECT Id FROM States WHERE Name='Dadra and Nagar Haveli and Daman and Diu'));

INSERT INTO Cities (Name, StateId) VALUES
('New Delhi', (SELECT Id FROM States WHERE Name='Delhi'));

INSERT INTO Cities (Name, StateId) VALUES
('Srinagar', (SELECT Id FROM States WHERE Name='Jammu and Kashmir')),
('Jammu', (SELECT Id FROM States WHERE Name='Jammu and Kashmir'));

INSERT INTO Cities (Name, StateId) VALUES
('Leh', (SELECT Id FROM States WHERE Name='Ladakh')),
('Kargil', (SELECT Id FROM States WHERE Name='Ladakh'));

INSERT INTO Cities (Name, StateId) VALUES
('Kavaratti', (SELECT Id FROM States WHERE Name='Lakshadweep'));

INSERT INTO Cities (Name, StateId) VALUES
('Puducherry', (SELECT Id FROM States WHERE Name='Puducherry')),
('Karaikal', (SELECT Id FROM States WHERE Name='Puducherry'));

