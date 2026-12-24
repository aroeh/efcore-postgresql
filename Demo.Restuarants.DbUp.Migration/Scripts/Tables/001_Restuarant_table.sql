CREATE TABLE IF NOT EXISTS restuarants
(
    id VARCHAR(50) PRIMARY KEY, 
    name VARCHAR(50) NOT NULL, 
    cuisinetype VARCHAR(30) NOT NULL, 
    website VARCHAR(100) NULL, 
    phone VARCHAR(20) NULL, 
    street VARCHAR(150) NOT NULL, 
    city VARCHAR(100) NOT NULL, 
    state CHAR(2) NOT NULL, 
    country VARCHAR(100) NOT NULL, 
    zipcode VARCHAR(10) NOT NULL
)