CREATE DATABASE IF NOT EXISTS library_db;
USE library_db;

CREATE TABLE IF NOT EXISTS books (
    id INT PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    author VARCHAR(200) NOT NULL,
    type ENUM('PHYSICAL', 'DIGITAL', 'AUDIO') NOT NULL,
    
    pages INT NULL,
    available_copies INT NULL,
    file_size_mb DOUBLE NULL,
    format VARCHAR(50) NULL,
    duration_minutes INT NULL,
    narrator VARCHAR(200) NULL
);