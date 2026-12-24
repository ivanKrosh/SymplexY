CREATE TABLE ConversationState (
    id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    chatid BIGINT NOT NULL,
    dialogid NVARCHAR(255) NOT NULL,
    step INT NOT NULL,
    cache NVARCHAR(MAX)
);

CREATE TABLE ApplicationUser (
	 id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	 telegramid BIGINT NOT NULL,
	 name NVARCHAR(255) NOT NULL,
	 surname NVARCHAR(255) NOT NULL,
	 phone VARCHAR(10),
	 email NVARCHAR(255),
	 lon DECIMAL(9,6),
	 lat DECIMAL(9,6)
);

CREATE TABLE FacilityType(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	name NVARCHAR(255) NOT NULL,
	emergencylevel NUMERIC(1) NOT NULL,
	parentid INT NOT NULL
);

CREATE TABLE City(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	name nvarchar(100) NOT NULL
);

CREATE TABLE Company(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	name NVARCHAR(255) NOT NULL,
	description NVARCHAR(1000) NOT NULL,
	cityid INT NOT NULL,
	address nvarchar(500) NOT NULL,
	image VARBINARY(MAX),
	lon DECIMAL(9,6),
    lat DECIMAL(9,6)
);

CREATE TABLE CompanyContact(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	companyid INT NOT NULL,
	type INT NOT NULL,
	contact NVARCHAR(255) NOT NULL,
	FOREIGN KEY (companyid) REFERENCES Company(id)
);

CREATE TABLE MeasureUnit(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	name NVARCHAR(100) NOT NULL,
	shortname NVARCHAR(20) NOT NULL
)

CREATE TABLE Facility(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	parentid INT,
	companyid INT NOT NULL,
	facilitytypeid INT NOT NULL,
	name NVARCHAR(255) NOT NULL,
	description NVARCHAR(1000),
	image VARBINARY(MAX),
	price decimal,
	amount NUMERIC,
	measureunitid INT,
	FOREIGN KEY (companyid) REFERENCES Company(id),
	FOREIGN KEY (facilitytypeid) REFERENCES FacilityType(id),
	FOREIGN KEY (measureunitid) REFERENCES MeasureUnit(id)
);

CREATE TABLE AttributeType(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	name NVARCHAR(255) NOT NULL,
	facilitytypeid INT NOT NULL,
	FOREIGN KEY (facilitytypeid) REFERENCES FacilityType(id)
);

CREATE TABLE Attribute(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	facilityid INT NOT NULL,
	attributetypeid INT NOT NULL,
	FOREIGN KEY (facilityid) REFERENCES Facility(id),
	FOREIGN KEY (attributetypeid) REFERENCES AttributeType(id)
);

CREATE TABLE AttributeValue(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	attributeid INT NOT NULL,
	value NVARCHAR(255) NOT NULL,
	FOREIGN KEY (attributeid) REFERENCES Attribute(id)
);

CREATE TABLE FacilityFilter
(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	applicationuserid INT NOT NULL,
	facilitytypeid INT NOT NULL,
	attributetypeid INT NOT NULL,
	FOREIGN KEY (applicationuserid) REFERENCES ApplicationUser(id),
	FOREIGN KEY (facilitytypeid) REFERENCES FacilityType(id),
	FOREIGN KEY (attributetypeid) REFERENCES AttributeType(id)
);

CREATE TABLE FacilityFilterValue(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	facilityfilterid INT NOT NULL,
	value NVARCHAR(255) NOT NULL,
	score INT NOT NULL,
	FOREIGN KEY (facilityfilterid) REFERENCES FacilityFilter(id)
);

CREATE TABLE UsageHistory(
	id INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	date DATETIME NOT NULL,
	applicationuserid INT NOT NULL,
	facilityid INT NOT NULL,
	FOREIGN KEY (applicationuserid) REFERENCES ApplicationUser(id),
	FOREIGN KEY (facilityid) REFERENCES Facility(id)
);