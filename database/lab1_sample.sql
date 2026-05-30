CREATE DATABASE IF NOT EXISTS lab1_petruchik_ivt5
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE lab1_petruchik_ivt5;

CREATE TABLE IF NOT EXISTS car_brands (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  name VARCHAR(255) NOT NULL,
  created_at TIMESTAMP NULL DEFAULT NULL,
  updated_at TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS car_models (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  car_brand_id BIGINT UNSIGNED NOT NULL,
  name VARCHAR(255) NOT NULL,
  body_type VARCHAR(100) NULL,
  created_at TIMESTAMP NULL DEFAULT NULL,
  updated_at TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (id),
  INDEX car_models_car_brand_id_index (car_brand_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS cars (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  car_model_id BIGINT UNSIGNED NOT NULL,
  manufacture_year INT NOT NULL,
  color VARCHAR(100) NOT NULL,
  vin VARCHAR(50) NOT NULL,
  registration_number VARCHAR(20) NOT NULL,
  daily_price DECIMAL(10, 2) NOT NULL,
  mileage INT NOT NULL DEFAULT 0,
  fuel_type VARCHAR(50) NOT NULL,
  transmission VARCHAR(50) NOT NULL,
  status VARCHAR(50) NOT NULL,
  created_at TIMESTAMP NULL DEFAULT NULL,
  updated_at TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (id),
  INDEX cars_car_model_id_index (car_model_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS uploaded_files (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  file_name VARCHAR(255) NOT NULL,
  original_name VARCHAR(255) NOT NULL,
  path VARCHAR(500) NOT NULL,
  rows_count INT NOT NULL DEFAULT 0,
  size INT NOT NULL DEFAULT 0,
  created_at TIMESTAMP NULL DEFAULT NULL,
  updated_at TIMESTAMP NULL DEFAULT NULL,
  PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT IGNORE INTO car_brands (id, name, created_at, updated_at) VALUES
(1, 'Hyundai', '2026-05-24 14:16:07', '2026-05-24 14:16:07'),
(2, 'Toyota', '2026-05-24 14:16:07', '2026-05-24 14:16:07'),
(3, 'Kia', '2026-05-24 14:16:07', '2026-05-24 14:16:07'),
(4, 'BMW', '2026-05-24 14:16:07', '2026-05-24 14:16:07'),
(5, 'Volkswagen', '2026-05-24 14:17:39', '2026-05-24 14:17:39');

INSERT IGNORE INTO car_models (id, car_brand_id, name, body_type, created_at, updated_at) VALUES
(1, 2, 'Camry', 'sedan', '2026-05-24 14:16:07', '2026-05-24 14:16:07'),
(2, 1, 'Tucson', 'suv', '2026-05-24 14:16:07', '2026-05-24 14:16:07'),
(3, 3, 'Rio', 'sedan', '2026-05-24 14:16:07', '2026-05-24 14:16:07'),
(4, 4, 'X5', 'suv', '2026-05-24 14:16:07', '2026-05-24 14:16:07'),
(5, 5, 'Polo', 'sedan', '2026-05-24 14:17:39', '2026-05-24 14:17:39');

INSERT IGNORE INTO cars (id, car_model_id, manufacture_year, color, vin, registration_number, daily_price, mileage, fuel_type, transmission, status, created_at, updated_at) VALUES
(1, 1, 2021, 'red', 'ZPNNLQRFZZF1JQC5L', 'O411ML', 3737.00, 168637, 'hybrid', 'automatic', 'available', '2026-05-24 14:16:07', '2026-05-31 01:37:19'),
(2, 2, 2022, 'black', 'KMHJ3812ANU000002', 'H555YN', 5200.00, 91000, 'gasoline', 'automatic', 'service', '2026-05-24 14:16:07', '2026-05-24 14:16:07'),
(3, 3, 2019, 'white', 'XWEDE411AK0000001', 'K321IA', 2400.00, 77000, 'gasoline', 'manual', 'available', '2026-05-24 14:16:07', '2026-05-24 14:16:07'),
(4, 4, 2020, 'blue', 'WBAKS410900A12345', 'B777MW', 8900.00, 53000, 'diesel', 'automatic', 'rented', '2026-05-24 14:16:07', '2026-05-24 14:16:07'),
(5, 5, 2018, 'silver', 'WVWZZZ6RZJU000003', 'P908LO', 2100.00, 104000, 'gasoline', 'manual', 'available', '2026-05-24 14:17:39', '2026-05-24 14:17:39');

INSERT IGNORE INTO uploaded_files (id, file_name, original_name, path, rows_count, size, created_at, updated_at) VALUES
(1, 'cars_import_sample.xlsx', 'cars_import_sample.xlsx', 'storage/app/uploads/cars_import_sample.xlsx', 5, 7101, '2026-05-24 14:17:39', '2026-05-24 14:17:39');
