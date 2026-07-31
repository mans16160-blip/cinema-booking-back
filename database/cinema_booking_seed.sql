-- ============================================================
-- Cinema Booking System - Seed Data
-- Run this AFTER cinema_booking_schema.sql
-- ============================================================

USE cinema_booking;

-- ============================================================
-- GENRES
-- ============================================================
INSERT INTO Genre (name) VALUES
('Action'),
('Sci-Fi'),
('Drama'),
('Comedy'),
('Thriller'),
('Animation'),
('Horror');

-- ============================================================
-- FILMS
-- ============================================================
INSERT INTO Film (title, release_date, runtime_minutes, thumbnail_url, trailer_url, description, age_rating, language, is_active) VALUES
('Interstellar', '2014-11-07', 169, 'https://example.com/thumbs/interstellar.jpg', 'https://example.com/trailers/interstellar', 'A team of explorers travel through a wormhole in space in an attempt to ensure humanity''s survival.', 'PG-13', 'English', TRUE),
('The Grand Budapest Hotel', '2014-03-28', 99, 'https://example.com/thumbs/gbh.jpg', 'https://example.com/trailers/gbh', 'The adventures of a legendary concierge at a famous European hotel between the wars.', 'R', 'English', TRUE),
('Spirited Away', '2001-07-20', 125, 'https://example.com/thumbs/spirited.jpg', 'https://example.com/trailers/spirited', 'A young girl wanders into a world ruled by gods and witches.', 'PG', 'Japanese', TRUE),
('Mad Max: Fury Road', '2015-05-15', 120, 'https://example.com/thumbs/madmax.jpg', 'https://example.com/trailers/madmax', 'In a post-apocalyptic wasteland, a woman rebels against a tyrannical ruler.', 'R', 'English', TRUE),
('Parasite', '2019-05-30', 132, 'https://example.com/thumbs/parasite.jpg', 'https://example.com/trailers/parasite', 'Greed and class discrimination threaten the newly formed symbiotic relationship between two families.', 'R', 'Korean', TRUE),
('Dune: Part Two', '2024-03-01', 166, 'https://example.com/thumbs/dune2.jpg', 'https://example.com/trailers/dune2', 'Paul Atreides unites with the Fremen to seek revenge against those who destroyed his family.', 'PG-13', 'English', TRUE),
('The Hangover', '2009-06-05', 100, 'https://example.com/thumbs/hangover.jpg', 'https://example.com/trailers/hangover', 'Three friends wake up with no memory of the previous night and a missing groom-to-be.', 'R', 'English', FALSE);

-- ============================================================
-- FILM <-> GENRE
-- ============================================================
INSERT INTO FilmGenre (film_id, genre_id) VALUES
(1, 2), (1, 3),                  -- Interstellar: Sci-Fi, Drama
(2, 3), (2, 4),                  -- Grand Budapest Hotel: Drama, Comedy
(3, 6), (3, 3),                  -- Spirited Away: Animation, Drama
(4, 1), (4, 2),                  -- Mad Max: Action, Sci-Fi
(5, 3), (5, 5),                  -- Parasite: Drama, Thriller
(6, 1), (6, 2),                  -- Dune 2: Action, Sci-Fi
(7, 4);                          -- Hangover: Comedy

-- ============================================================
-- SALONS
-- ============================================================
INSERT INTO Salon (name, capacity, screen_type) VALUES
('Salon 1', 80, 'Standard'),
('Salon 2', 60, 'Standard'),
('Salon 3 - IMAX', 120, 'IMAX'),
('Salon 4', 40, 'FourDX');

-- ============================================================
-- SEATS
-- Salon 1: rows A-H, 10 seats each (80 seats)
-- Salon 2: rows A-F, 10 seats each (60 seats)
-- Salon 3: rows A-L, 10 seats each (120 seats)
-- Salon 4: rows A-D, 10 seats each (40 seats)
-- Using a stored procedure to generate rows programmatically
-- ============================================================

DELIMITER $$

CREATE PROCEDURE seed_seats(IN p_salon_id INT, IN p_rows INT, IN p_seats_per_row INT)
BEGIN
    DECLARE r INT DEFAULT 0;
    DECLARE s INT DEFAULT 0;
    DECLARE row_char CHAR(1);

    WHILE r < p_rows DO
        SET row_char = CHAR(65 + r); -- 65 = 'A'
        SET s = 1;
        WHILE s <= p_seats_per_row DO
            INSERT INTO Seat (salon_id, row_label, seat_number, seat_type)
            VALUES (
                p_salon_id,
                row_char,
                s,
                CASE
                    WHEN row_char = CHAR(65 + p_rows - 1) THEN 'Wheelchair'  -- back row has wheelchair spots
                    WHEN row_char IN ('A', 'B') THEN 'VIP'                    -- front rows are VIP
                    ELSE 'Standard'
                END
            );
            SET s = s + 1;
        END WHILE;
        SET r = r + 1;
    END WHILE;
END$$

DELIMITER ;

CALL seed_seats(1, 8, 10);   -- Salon 1: 80 seats
CALL seed_seats(2, 6, 10);   -- Salon 2: 60 seats
CALL seed_seats(3, 12, 10);  -- Salon 3 (IMAX): 120 seats
CALL seed_seats(4, 4, 10);   -- Salon 4: 40 seats

DROP PROCEDURE seed_seats;

-- ============================================================
-- SCREENINGS
-- ============================================================
INSERT INTO Screening (film_id, salon_id, start_datetime, language, subtitles, base_price, status) VALUES
(1, 3, '2026-07-11 18:00:00', 'English', NULL, 14.50, 'Scheduled'),      -- Interstellar, IMAX
(1, 1, '2026-07-12 21:00:00', 'English', NULL, 10.00, 'Scheduled'),
(2, 2, '2026-07-11 16:30:00', 'English', NULL, 9.50, 'Scheduled'),
(3, 1, '2026-07-13 15:00:00', 'Japanese', 'English', 10.00, 'Scheduled'),
(4, 3, '2026-07-11 20:30:00', 'English', NULL, 14.50, 'Scheduled'),
(5, 2, '2026-07-14 19:00:00', 'Korean', 'English', 9.50, 'Scheduled'),
(6, 4, '2026-07-12 19:30:00', 'English', NULL, 16.00, 'Scheduled'),      -- Dune 2, 4DX
(6, 3, '2026-07-13 21:00:00', 'English', NULL, 14.50, 'Scheduled'),
(1, 1, '2026-07-05 18:00:00', 'English', NULL, 10.00, 'Completed');      -- past screening

-- ============================================================
-- USERS
-- Password hashes below are placeholders (BCrypt hash of "Password123!")
-- Replace with real hashes generated by your app once auth is built
-- ============================================================
INSERT INTO User (email, password_hash, full_name, role) VALUES
('admin@cinema.com', '$2a$11$examplehashadminplaceholder000000000000000000000000', 'Admin User', 'Admin'),
('alice@example.com', '$2a$11$examplehashaliceplaceholder000000000000000000000000', 'Alice Johnson', 'Customer'),
('bob@example.com', '$2a$11$examplehashbobplaceholder0000000000000000000000000', 'Bob Smith', 'Customer'),
('carla@example.com', '$2a$11$examplehashcarlaplaceholder00000000000000000000000', 'Carla Nguyen', 'Customer');

-- ============================================================
-- BOOKINGS + BOOKINGSEATS
-- One confirmed booking with 2 seats on screening 1 (Interstellar, IMAX)
-- ============================================================
INSERT INTO Booking (user_id, screening_id, status, total_price, expires_at) VALUES
(2, 1, 'Confirmed', 29.00, NULL);

SET @booking1_id = LAST_INSERT_ID();

-- Grab two seat ids from Salon 3 (screening 1's salon) row A
INSERT INTO BookingSeat (booking_id, screening_id, seat_id, price, status)
SELECT @booking1_id, 1, id, 14.50, 'Booked'
FROM Seat
WHERE salon_id = 3 AND row_label = 'A' AND seat_number IN (1, 2);

-- Payment for that booking
INSERT INTO Payment (booking_id, amount, provider, provider_transaction_id, status) VALUES
(@booking1_id, 29.00, 'Stripe', 'pi_test_1234567890', 'Succeeded');

-- A second booking, still pending (to test the hold/expiry flow)
INSERT INTO Booking (user_id, screening_id, status, total_price, expires_at) VALUES
(3, 5, 'Pending', 14.50, DATE_ADD(NOW(), INTERVAL 5 MINUTE));

SET @booking2_id = LAST_INSERT_ID();

INSERT INTO BookingSeat (booking_id, screening_id, seat_id, price, status)
SELECT @booking2_id, 5, id, 14.50, 'Held'
FROM Seat
WHERE salon_id = 3 AND row_label = 'C' AND seat_number = 5;

-- ============================================================
-- PROMOTIONS
-- ============================================================
INSERT INTO Promotion (code, discount_percent, valid_from, valid_to, usage_limit, times_used) VALUES
('SUMMER10', 10.00, '2026-06-01', '2026-08-31', 500, 12),
('STUDENT15', 15.00, '2026-01-01', '2026-12-31', NULL, 340),
('WELCOME20', 20.00, '2026-01-01', '2026-12-31', 1000, 985);
