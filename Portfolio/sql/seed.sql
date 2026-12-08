TRUNCATE TABLE portfolio.project_image, portfolio.project, portfolio.course RESTART IDENTITY CASCADE;

-- 2. Insert courses (gets course_id 1 and 2)
INSERT INTO portfolio.course (course_code, course_title, units, term_taken) VALUES
('IT-DBMS', 'Database Management and Web Systems', 3, '1st Sem 2026-2027'),
('IT-PROG2', 'Object-Oriented Programming', 3, '2nd Sem 2025-2026');

-- 3. Insert projects (gets project_id 1 and 2)
INSERT INTO portfolio.project (course_id, title, description) VALUES
(1, 'Library Lending System', 'ASP.NET Core MVC web app connected to Supabase PostgreSQL using Npgsql.'),
(1, 'Student Portfolio', 'Database-driven portfolio with transactional image saving and validation.');

-- 4. Insert unique Nailong image URLs matching project_id 1 and 2
INSERT INTO portfolio.project_image (project_id, image_url) VALUES
(1, 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSUntLxXsccGKxg0huUoG3gPIaxCAVnwH_tnTGHh0zGPQ&s=10'),
(2, 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ7CPl2TdVIgMpF227B_--Em29h2CW_H1CZ_-pcqexoUQ&s=10'),
(1, 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS9KMx-2kCeHMooq1nsaVOG_ECTOp69d38xGnwNNF8s-g&s=10');
