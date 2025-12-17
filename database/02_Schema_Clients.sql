USE LibraryDB;

DROP TABLE IF EXISTS Emprunts;
DROP TABLE IF EXISTS Clients;

CREATE TABLE Clients
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nom VARCHAR(150) NOT NULL,
    Prenom VARCHAR(150) NOT NULL,
    Adresse VARCHAR(250) NOT NULL,
    Email VARCHAR(150) NOT NULL,
    Telephone VARCHAR(50) NOT NULL,
    DateCreation DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DateModification DATETIME NULL
) ENGINE=InnoDB;

DELIMITER $$

DROP PROCEDURE IF EXISTS PS_Clients_Upsert $$
CREATE PROCEDURE PS_Clients_Upsert (
    IN p_Id INT,
    IN p_Nom VARCHAR(150),
    IN p_Prenom VARCHAR(150),
    IN p_Adresse VARCHAR(250),
    IN p_Email VARCHAR(150),
    IN p_Telephone VARCHAR(50)
)
BEGIN
    IF p_Id IS NULL OR NOT EXISTS (SELECT 1 FROM Clients WHERE Id = p_Id) THEN
        INSERT INTO Clients (Nom, Prenom, Adresse, Email, Telephone)
        VALUES (p_Nom, p_Prenom, p_Adresse, p_Email, p_Telephone);

        SELECT Id, Nom, Prenom, Adresse, Email, Telephone
        FROM Clients
        WHERE Id = LAST_INSERT_ID();
    ELSE
        UPDATE Clients
        SET Nom = p_Nom,
            Prenom = p_Prenom,
            Adresse = p_Adresse,
            Email = p_Email,
            Telephone = p_Telephone,
            DateModification = NOW()
        WHERE Id = p_Id;

        SELECT Id, Nom, Prenom, Adresse, Email, Telephone
        FROM Clients
        WHERE Id = p_Id;
    END IF;
END $$

DROP PROCEDURE IF EXISTS PS_Clients_GetAll $$
CREATE PROCEDURE PS_Clients_GetAll ()
BEGIN
    SELECT Id,
           Nom,
           Prenom,
           Adresse,
           Email,
           Telephone
    FROM Clients
    ORDER BY Nom, Prenom;
END $$

DROP PROCEDURE IF EXISTS PS_GetRapportClient $$
CREATE PROCEDURE PS_GetRapportClient (
    IN p_ClientId INT
)
BEGIN
    -- Emprunts en cours
    SELECT e.Id AS EmpruntId,
           e.LivreId,
           l.Titre,
           e.DateRetrait,
           e.DateRetourPrevue
    FROM Emprunts e
    INNER JOIN Livres l ON l.Id = e.LivreId
    WHERE e.ClientId = p_ClientId
      AND e.DateRetourReelle IS NULL;

    -- Livres en retard
    SELECT e.Id AS EmpruntId,
           e.LivreId,
           l.Titre,
           e.DateRetrait,
           e.DateRetourPrevue,
           DATEDIFF(NOW(), e.DateRetourPrevue) AS JoursRetard
    FROM Emprunts e
    INNER JOIN Livres l ON l.Id = e.LivreId
    WHERE e.ClientId = p_ClientId
      AND e.DateRetourPrevue < NOW()
      AND e.DateRetourReelle IS NULL;

    -- Statistiques
    SELECT MAX(e.DateRetrait) AS DerniereVisite,
           SUM(CASE WHEN e.DateRetourReelle IS NULL THEN 1 ELSE 0 END) AS LivresActifs
    FROM Emprunts e
    WHERE e.ClientId = p_ClientId;
END $$

DELIMITER ;
