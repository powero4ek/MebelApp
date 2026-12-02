-- База данных «Комфорт»: подсистема «Продукция»
-- СУБД: SQLite 3. Схема в 3НФ, схема именования: snake_case, <таблица>_id для ключей.
PRAGMA foreign_keys = ON;

DROP TABLE IF EXISTS product_workshop;
DROP TABLE IF EXISTS product;
DROP TABLE IF EXISTS workshop;
DROP TABLE IF EXISTS workshop_type;
DROP TABLE IF EXISTS material_type;
DROP TABLE IF EXISTS product_type;

CREATE TABLE product_type (
    product_type_id          INTEGER PRIMARY KEY AUTOINCREMENT,
    product_type_name        TEXT    NOT NULL UNIQUE,
    product_type_coefficient REAL    NOT NULL CHECK (product_type_coefficient > 0)
);

CREATE TABLE material_type (
    material_type_id           INTEGER PRIMARY KEY AUTOINCREMENT,
    material_type_name         TEXT    NOT NULL UNIQUE,
    material_type_loss_percent REAL    NOT NULL CHECK (material_type_loss_percent >= 0)
);

CREATE TABLE workshop_type (
    workshop_type_id   INTEGER PRIMARY KEY AUTOINCREMENT,
    workshop_type_name TEXT    NOT NULL UNIQUE
);

CREATE TABLE workshop (
    workshop_id          INTEGER PRIMARY KEY AUTOINCREMENT,
    workshop_name        TEXT    NOT NULL UNIQUE,
    workshop_type_id     INTEGER NOT NULL REFERENCES workshop_type (workshop_type_id),
    workshop_staff_count INTEGER NOT NULL CHECK (workshop_staff_count > 0)
);

CREATE TABLE product (
    product_id                INTEGER PRIMARY KEY AUTOINCREMENT,
    product_article           INTEGER NOT NULL CHECK (product_article > 0),
    product_type_id           INTEGER NOT NULL REFERENCES product_type (product_type_id),
    product_name              TEXT    NOT NULL,
    product_min_partner_price NUMERIC NOT NULL CHECK (product_min_partner_price >= 0),
    material_type_id          INTEGER NOT NULL REFERENCES material_type (material_type_id)
);

CREATE TABLE product_workshop (
    product_id                 INTEGER NOT NULL REFERENCES product (product_id) ON DELETE CASCADE,
    workshop_id                INTEGER NOT NULL REFERENCES workshop (workshop_id),
    manufacturing_time_hours   REAL    NOT NULL CHECK (manufacturing_time_hours >= 0),
    PRIMARY KEY (product_id, workshop_id)
);

CREATE INDEX ix_product_product_type_id  ON product (product_type_id);
CREATE INDEX ix_product_material_type_id ON product (material_type_id);
CREATE INDEX ix_workshop_workshop_type_id ON workshop (workshop_type_id);
CREATE INDEX ix_product_workshop_workshop_id ON product_workshop (workshop_id);

-- Импорт данных из файлов заказчика (названия очищены от лишних и неразрывных пробелов)
INSERT INTO product_type (product_type_id, product_type_name, product_type_coefficient) VALUES
    (1, 'Гостиные', 3.5),
    (2, 'Прихожие', 5.6),
    (3, 'Мягкая мебель', 3.0),
    (4, 'Кровати', 4.7),
    (5, 'Шкафы', 1.5),
    (6, 'Комоды', 2.3);

INSERT INTO material_type (material_type_id, material_type_name, material_type_loss_percent) VALUES
    (1, 'Мебельный щит из массива дерева', 0.008),
    (2, 'Ламинированное ДСП', 0.007),
    (3, 'Фанера', 0.0055),
    (4, 'МДФ', 0.003);

INSERT INTO workshop_type (workshop_type_id, workshop_type_name) VALUES
    (1, 'Проектирование'),
    (2, 'Обработка'),
    (3, 'Сушка'),
    (4, 'Сборка');

INSERT INTO workshop (workshop_id, workshop_name, workshop_type_id, workshop_staff_count) VALUES
    (1, 'Проектный', 1, 4),
    (2, 'Расчетный', 1, 5),
    (3, 'Раскроя', 2, 5),
    (4, 'Обработки', 2, 6),
    (5, 'Сушильный', 3, 3),
    (6, 'Покраски', 2, 5),
    (7, 'Столярный', 2, 7),
    (8, 'Изготовления изделий из искусственного камня и композитных материалов', 2, 3),
    (9, 'Изготовления мягкой мебели', 2, 5),
    (10, 'Монтажа стеклянных, зеркальных вставок и других изделий', 4, 2),
    (11, 'Сборки', 4, 6),
    (12, 'Упаковки', 4, 4);

INSERT INTO product (product_id, product_article, product_type_id, product_name, product_min_partner_price, material_type_id) VALUES
    (1, 1549922, 1, 'Комплект мебели для гостиной Ольха горная', 160507, 1),
    (2, 1018556, 1, 'Стенка для гостиной Вишня темная', 216907, 1),
    (3, 3028272, 2, 'Прихожая Венге Винтаж', 24970, 2),
    (4, 3029272, 2, 'Тумба с вешалкой Дуб натуральный', 18206, 2),
    (5, 3028248, 2, 'Прихожая-комплект Дуб темный', 177509, 1),
    (6, 7118827, 3, 'Диван-кровать угловой Книжка', 85900, 1),
    (7, 7137981, 3, 'Диван модульный Телескоп', 75900, 1),
    (8, 7029787, 3, 'Диван-кровать Соло', 120345, 1),
    (9, 7758953, 3, 'Детский диван Выкатной', 25990, 3),
    (10, 6026662, 4, 'Кровать с подъемным механизмом с матрасом 1600х2000 Венге', 69500, 1),
    (11, 6159043, 4, 'Кровать с матрасом 90х2000 Венге', 55600, 2),
    (12, 6588376, 4, 'Кровать универсальная Дуб натуральный', 37900, 2),
    (13, 6758375, 4, 'Кровать с ящиками Ясень белый', 46750, 3),
    (14, 2759324, 5, 'Шкаф-купе 3-х дверный Сосна белая', 131560, 2),
    (15, 2118827, 5, 'Стеллаж Бук натуральный', 38700, 1),
    (16, 2559898, 5, 'Шкаф 4 дверный с ящиками Ясень серый', 160151, 3),
    (17, 2259474, 5, 'Шкаф-пенал Береза белый', 40500, 3),
    (18, 4115947, 6, 'Комод 6 ящиков Вишня светлая', 61235, 1),
    (19, 4033136, 6, 'Комод 4 ящика Вишня светлая', 41200, 1),
    (20, 4028048, 6, 'Тумба под ТВ', 12350, 4);

INSERT INTO product_workshop (product_id, workshop_id, manufacturing_time_hours) VALUES
    (10, 8, 2.0),
    (20, 8, 2.7),
    (6, 9, 4.2),
    (7, 9, 4.5),
    (8, 9, 4.7),
    (9, 9, 4.0),
    (11, 9, 5.5),
    (2, 10, 0.3),
    (3, 10, 0.5),
    (5, 10, 0.3),
    (10, 10, 0.5),
    (14, 10, 0.5),
    (20, 10, 1.0),
    (1, 4, 0.5),
    (2, 4, 0.3),
    (3, 4, 0.5),
    (4, 4, 0.5),
    (5, 4, 0.5),
    (6, 4, 0.5),
    (7, 4, 0.5),
    (8, 4, 0.5),
    (9, 4, 0.3),
    (10, 4, 0.6),
    (11, 4, 1.0),
    (12, 4, 0.8),
    (13, 4, 2.0),
    (14, 4, 0.5),
    (15, 4, 0.3),
    (16, 4, 1.5),
    (17, 4, 1.0),
    (18, 4, 0.5),
    (19, 4, 0.4),
    (20, 4, 0.5),
    (1, 6, 0.3),
    (2, 6, 0.4),
    (5, 6, 0.5),
    (6, 6, 0.5),
    (7, 6, 1.0),
    (8, 6, 0.5),
    (9, 6, 0.5),
    (10, 6, 0.4),
    (13, 6, 1.5),
    (15, 6, 1.0),
    (17, 6, 2.5),
    (18, 6, 1.0),
    (19, 6, 0.4),
    (20, 6, 0.5),
    (1, 1, 1.0),
    (2, 1, 1.0),
    (5, 1, 1.5),
    (8, 1, 0.5),
    (14, 1, 2.0),
    (15, 1, 1.0),
    (20, 1, 1.0),
    (1, 3, 1.0),
    (2, 3, 1.0),
    (3, 3, 1.0),
    (4, 3, 1.0),
    (5, 3, 1.0),
    (6, 3, 1.0),
    (7, 3, 1.0),
    (8, 3, 0.5),
    (9, 3, 0.7),
    (10, 3, 1.0),
    (11, 3, 1.0),
    (12, 3, 1.1),
    (13, 3, 2.0),
    (14, 3, 1.0),
    (15, 3, 1.0),
    (16, 3, 1.0),
    (17, 3, 1.0),
    (18, 3, 1.0),
    (19, 3, 1.0),
    (20, 3, 0.6),
    (1, 2, 0.4),
    (2, 2, 1.0),
    (5, 2, 0.5),
    (8, 2, 0.5),
    (14, 2, 1.0),
    (15, 2, 0.7),
    (20, 2, 0.4),
    (2, 11, 1.0),
    (3, 11, 1.0),
    (5, 11, 0.5),
    (6, 11, 0.5),
    (7, 11, 0.3),
    (12, 11, 0.8),
    (13, 11, 0.3),
    (14, 11, 1.5),
    (15, 11, 0.3),
    (16, 11, 2.0),
    (18, 11, 0.3),
    (20, 11, 1.0),
    (1, 7, 1.5),
    (2, 7, 1.0),
    (5, 7, 1.0),
    (7, 7, 0.5),
    (8, 7, 0.5),
    (9, 7, 1.0),
    (15, 7, 0.5),
    (16, 7, 1.0),
    (17, 7, 3.0),
    (18, 7, 2.0),
    (19, 7, 2.0),
    (1, 5, 2.0),
    (2, 5, 2.0),
    (5, 5, 2.0),
    (6, 5, 2.0),
    (7, 5, 2.0),
    (15, 5, 2.0),
    (18, 5, 2.0),
    (19, 5, 2.0),
    (1, 12, 0.3),
    (4, 12, 0.5),
    (5, 12, 0.2),
    (6, 12, 0.3),
    (7, 12, 0.2),
    (8, 12, 0.3),
    (9, 12, 0.5),
    (10, 12, 0.5),
    (11, 12, 0.5),
    (12, 12, 0.3),
    (13, 12, 0.2),
    (14, 12, 0.5),
    (15, 12, 0.2),
    (16, 12, 0.5),
    (17, 12, 0.5),
    (18, 12, 0.2),
    (19, 12, 0.2),
    (20, 12, 0.3);
