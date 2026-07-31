-- ============================================================
-- Cinema Booking System - MySQL Schema
-- ============================================================

CREATE DATABASE IF NOT EXISTS cinema_booking
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE cinema_booking;

-- ============================================================
-- CORE CATALOG
-- ============================================================

CREATE TABLE Film (
    id                  INT AUTO_INCREMENT PRIMARY KEY,
    title               VARCHAR(255)    NOT NULL,
    release_date        DATE            NOT NULL,
    runtime_minutes     INT             NOT NULL,
    thumbnail_url       VARCHAR(500),
    trailer_url         VARCHAR(500),
    description         TEXT,
    age_rating          VARCHAR(10),
    language            VARCHAR(50),
    is_active           BOOLEAN         NOT NULL DEFAULT TRUE,
    created_at          TIMESTAMP       NOT NULL DEFAULT CURRENT_TIMESTAMP,

    INDEX idx_film_title (title),
    INDEX idx_film_active (is_active)
) ENGINE=InnoDB;

CREATE TABLE Genre (
    id      INT AUTO_INCREMENT PRIMARY KEY,
    name    VARCHAR(100) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE FilmGenre (
    film_id     INT NOT NULL,
    genre_id    INT NOT NULL,

    PRIMARY KEY (film_id, genre_id),
    CONSTRAINT fk_filmgenre_film
        FOREIGN KEY (film_id) REFERENCES Film(id)
        ON DELETE CASCADE,
    CONSTRAINT fk_filmgenre_genre
        FOREIGN KEY (genre_id) REFERENCES Genre(id)
        ON DELETE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- VENUE
-- ============================================================

CREATE TABLE Salon (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    name            VARCHAR(100)    NOT NULL,
    capacity        INT             NOT NULL,
    screen_type     ENUM('Standard', 'IMAX', '3D', '4DX') NOT NULL DEFAULT 'Standard'
) ENGINE=InnoDB;

CREATE TABLE Seat (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    salon_id        INT             NOT NULL,
    row_label       VARCHAR(5)      NOT NULL,
    seat_number     INT             NOT NULL,
    seat_type       ENUM('Standard', 'VIP', 'Wheelchair') NOT NULL DEFAULT 'Standard',

    CONSTRAINT fk_seat_salon
        FOREIGN KEY (salon_id) REFERENCES Salon(id)
        ON DELETE CASCADE,
    CONSTRAINT uq_seat_position
        UNIQUE (salon_id, row_label, seat_number)
) ENGINE=InnoDB;

-- ============================================================
-- SCHEDULING
-- ============================================================

CREATE TABLE Screening (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    film_id         INT             NOT NULL,
    salon_id        INT             NOT NULL,
    start_datetime  DATETIME        NOT NULL,
    language        VARCHAR(50),
    subtitles       VARCHAR(50),
    base_price      DECIMAL(6,2)    NOT NULL,
    status          ENUM('Scheduled', 'Cancelled', 'Completed') NOT NULL DEFAULT 'Scheduled',
    created_at      TIMESTAMP       NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_screening_film
        FOREIGN KEY (film_id) REFERENCES Film(id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_screening_salon
        FOREIGN KEY (salon_id) REFERENCES Salon(id)
        ON DELETE RESTRICT,

    INDEX idx_screening_film (film_id),
    INDEX idx_screening_salon_time (salon_id, start_datetime),
    INDEX idx_screening_start (start_datetime)
) ENGINE=InnoDB;

-- ============================================================
-- USERS
-- ============================================================

CREATE TABLE User (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    email           VARCHAR(255)    NOT NULL UNIQUE,
    password_hash   VARCHAR(255)    NOT NULL,
    full_name       VARCHAR(255)    NOT NULL,
    role            ENUM('Customer', 'Admin') NOT NULL DEFAULT 'Customer',
    created_at      TIMESTAMP       NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ============================================================
-- BOOKING / PAYMENT
-- ============================================================

CREATE TABLE Booking (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    user_id         INT             NOT NULL,
    screening_id    INT             NOT NULL,
    status          ENUM('Pending', 'Confirmed', 'Cancelled', 'Expired') NOT NULL DEFAULT 'Pending',
    total_price     DECIMAL(8,2)    NOT NULL DEFAULT 0,
    created_at      TIMESTAMP       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    expires_at      TIMESTAMP       NULL,

    CONSTRAINT fk_booking_user
        FOREIGN KEY (user_id) REFERENCES User(id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_booking_screening
        FOREIGN KEY (screening_id) REFERENCES Screening(id)
        ON DELETE RESTRICT,

    INDEX idx_booking_user (user_id),
    INDEX idx_booking_screening (screening_id),
    INDEX idx_booking_status_expiry (status, expires_at)
) ENGINE=InnoDB;

-- BookingSeat: the concurrency-critical table.
-- generated column + unique index enforces "one active seat per screening"
-- at the database level, not just in application code.
CREATE TABLE BookingSeat (
    id                  INT AUTO_INCREMENT PRIMARY KEY,
    booking_id          INT             NOT NULL,
    screening_id        INT             NOT NULL,
    seat_id             INT             NOT NULL,
    price               DECIMAL(6,2)    NOT NULL,
    status              ENUM('Held', 'Booked', 'Cancelled') NOT NULL DEFAULT 'Held',

    -- generated column: NULL when cancelled, so the unique index below
    -- only blocks duplicates among active (non-cancelled) rows
    active_seat_lock    INT GENERATED ALWAYS AS (
                            CASE WHEN status <> 'Cancelled' THEN seat_id ELSE NULL END
                        ) STORED,

    CONSTRAINT fk_bookingseat_booking
        FOREIGN KEY (booking_id) REFERENCES Booking(id)
        ON DELETE CASCADE,
    CONSTRAINT fk_bookingseat_screening
        FOREIGN KEY (screening_id) REFERENCES Screening(id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_bookingseat_seat
        FOREIGN KEY (seat_id) REFERENCES Seat(id)
        ON DELETE RESTRICT,

    -- prevents two active bookings from claiming the same seat
    -- at the same screening
    CONSTRAINT uq_active_seat_per_screening
        UNIQUE (screening_id, active_seat_lock),

    INDEX idx_bookingseat_booking (booking_id)
) ENGINE=InnoDB;

CREATE TABLE Payment (
    id                          INT AUTO_INCREMENT PRIMARY KEY,
    booking_id                  INT            NOT NULL,
    amount                      DECIMAL(8,2)   NOT NULL,
    provider                    VARCHAR(50)    NOT NULL,
    provider_transaction_id     VARCHAR(255),
    status                      ENUM('Pending', 'Succeeded', 'Failed', 'Refunded') NOT NULL DEFAULT 'Pending',
    created_at                  TIMESTAMP      NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_payment_booking
        FOREIGN KEY (booking_id) REFERENCES Booking(id)
        ON DELETE RESTRICT,

    INDEX idx_payment_booking (booking_id)
) ENGINE=InnoDB;

-- ============================================================
-- OPTIONAL: PROMOTIONS
-- ============================================================

CREATE TABLE Promotion (
    id                  INT AUTO_INCREMENT PRIMARY KEY,
    code                VARCHAR(50)     NOT NULL UNIQUE,
    discount_percent    DECIMAL(5,2)    NOT NULL,
    valid_from          DATE            NOT NULL,
    valid_to            DATE            NOT NULL,
    usage_limit         INT,
    times_used          INT             NOT NULL DEFAULT 0
) ENGINE=InnoDB;
