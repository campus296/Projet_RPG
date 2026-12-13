
// Reset the map and character positions in the tp2_test database
USE tp2_test;

ROLLBACK;

SET SQL_SAFE_UPDATES = 0;

START TRANSACTION;

UPDATE personnages
SET VilleDomicileX = NULL,
    VilleDomicileY = NULL;

DELETE FROM instancemonsters;

DELETE FROM tuilesdecouvertes;

DELETE FROM tile;

COMMIT;

// Reset the position of characters to their home city coordinates if they are not null
SET SQL_SAFE_UPDATES = 1;

SET SQL_SAFE_UPDATES = 0;

UPDATE personnages
SET PositionX = VilleDomicileX,
    PositionY = VilleDomicileY
WHERE VilleDomicileX IS NOT NULL
AND VilleDomicileY IS NOT NULL;

SET SQL_SAFE_UPDATES = 1;

// Insert the tiles discovered by each character based on their current position
INSERT INTO tuilesdecouvertes
    (IdPersonnage, PositionX, PositionY)
SELECT
    p.IdPersonnage,
    t.PositionX,
    t.PositionY
FROM personnages p
JOIN tile t
    ON ABS(t.PositionX - p.PositionX) <= 1
    AND ABS(t.PositionY - p.PositionY) <= 1
WHERE NOT EXISTS (
    SELECT 1
    FROM tuilesdecouvertes td
    WHERE td.IdPersonnage = p.IdPersonnage
    AND td.PositionX = t.PositionX
    AND td.PositionY = t.PositionY
);
