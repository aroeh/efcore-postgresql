CREATE TABLE IF NOT EXISTS restuaranthours
(
    id VARCHAR(50) PRIMARY KEY, 
    restuarantid VARCHAR(50) NOT NULL,
    dayofweek VARCHAR(10) NOT NULL,
    opentime VARCHAR(10) NOT NULL,
    closetime VARCHAR(10) NOT NULL,
    constraint fk_restuaranthours_restuarantid foreign key (restuarantid)  REFERENCES restuarants (id)
)