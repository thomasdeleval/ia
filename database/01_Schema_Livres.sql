USE LibraryDB;

DROP TABLE IF EXISTS Emprunts;
DROP TABLE IF EXISTS Livres;

CREATE TABLE Livres
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Titre VARCHAR(200) NOT NULL,
    Auteur VARCHAR(200) NOT NULL,
    ISBN VARCHAR(20) NOT NULL UNIQUE,
    AnneePublication INT NOT NULL,
    EstEmprunte TINYINT(1) NOT NULL DEFAULT 0,
    DateCreation DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DateModification DATETIME NULL
) ENGINE=InnoDB;

DELIMITER $$

DROP PROCEDURE IF EXISTS PS_Livres_Upsert $$
CREATE PROCEDURE PS_Livres_Upsert (
    IN p_Id INT,
    IN p_Titre VARCHAR(200),
    IN p_Auteur VARCHAR(200),
    IN p_ISBN VARCHAR(20),
    IN p_AnneePublication INT,
    IN p_EstEmprunte TINYINT(1)
)
BEGIN
    IF p_Id IS NULL OR NOT EXISTS (SELECT 1 FROM Livres WHERE Id = p_Id) THEN
        INSERT INTO Livres (Titre, Auteur, ISBN, AnneePublication, EstEmprunte)
        VALUES (p_Titre, p_Auteur, p_ISBN, p_AnneePublication, COALESCE(p_EstEmprunte, 0));

        SELECT Id,
               Titre,
               Auteur,
               ISBN,
               AnneePublication,
               EstEmprunte
        FROM Livres
        WHERE Id = LAST_INSERT_ID();
    ELSE
        UPDATE Livres
        SET Titre = p_Titre,
            Auteur = p_Auteur,
            ISBN = p_ISBN,
            AnneePublication = p_AnneePublication,
            EstEmprunte = COALESCE(p_EstEmprunte, 0),
            DateModification = NOW()
        WHERE Id = p_Id;

        SELECT Id,
               Titre,
               Auteur,
               ISBN,
               AnneePublication,
               EstEmprunte
        FROM Livres
        WHERE Id = p_Id;
    END IF;
END $$

DROP PROCEDURE IF EXISTS PS_Livres_GetAll $$
CREATE PROCEDURE PS_Livres_GetAll ()
BEGIN
    SELECT Id,
           Titre,
           Auteur,
           ISBN,
           AnneePublication,
           EstEmprunte
    FROM Livres
    ORDER BY Titre;
END $$

DROP PROCEDURE IF EXISTS PS_GetStatutLivre $$
CREATE PROCEDURE PS_GetStatutLivre (
    IN p_LivreId INT
)
BEGIN
    SELECT l.Id AS LivreId,
           l.Titre,
           l.EstEmprunte,
           e.Id AS EmpruntId,
           c.Id AS ClientId,
           c.Nom,
           c.Prenom,
           e.DateRetourPrevue
    FROM Livres l
    LEFT JOIN Emprunts e ON e.LivreId = l.Id AND e.DateRetourReelle IS NULL
    LEFT JOIN Clients c ON c.Id = e.ClientId
    WHERE l.Id = p_LivreId;
END $$

DELIMITER ;
