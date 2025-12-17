USE LibraryDB;

DROP TABLE IF EXISTS Emprunts;

CREATE TABLE Emprunts
(
    Id INT AUTO_INCREMENT PRIMARY KEY,
    LivreId INT NOT NULL,
    ClientId INT NOT NULL,
    DateRetrait DATETIME NOT NULL,
    DateRetourPrevue DATETIME NOT NULL,
    DateRetourReelle DATETIME NULL,
    CONSTRAINT FK_Emprunts_Livres FOREIGN KEY (LivreId) REFERENCES Livres(Id) ON DELETE RESTRICT,
    CONSTRAINT FK_Emprunts_Clients FOREIGN KEY (ClientId) REFERENCES Clients(Id) ON DELETE RESTRICT
) ENGINE=InnoDB;

DELIMITER $$

DROP PROCEDURE IF EXISTS PS_CreerEmprunt $$
CREATE PROCEDURE PS_CreerEmprunt (
    IN p_LivreId INT,
    IN p_ClientId INT,
    IN p_DateRetrait DATETIME,
    IN p_DateRetourPrevue DATETIME
)
BEGIN
    IF EXISTS (SELECT 1 FROM Livres WHERE Id = p_LivreId AND EstEmprunte = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Le livre est déjà emprunté.';
    END IF;

    INSERT INTO Emprunts (LivreId, ClientId, DateRetrait, DateRetourPrevue)
    VALUES (p_LivreId, p_ClientId, p_DateRetrait, p_DateRetourPrevue);

    UPDATE Livres
    SET EstEmprunte = 1,
        DateModification = NOW()
    WHERE Id = p_LivreId;

    SELECT e.Id AS EmpruntId,
           e.LivreId,
           l.Titre AS LivreTitre,
           e.ClientId,
           c.Nom,
           c.Prenom,
           e.DateRetrait,
           e.DateRetourPrevue,
           e.DateRetourReelle
    FROM Emprunts e
    INNER JOIN Livres l ON l.Id = e.LivreId
    INNER JOIN Clients c ON c.Id = e.ClientId
    WHERE e.Id = LAST_INSERT_ID();
END $$

DROP PROCEDURE IF EXISTS PS_RetournerLivre $$
CREATE PROCEDURE PS_RetournerLivre (
    IN p_EmpruntId INT,
    IN p_DateRetourReelle DATETIME
)
BEGIN
    DECLARE v_LivreId INT;

    SELECT LivreId INTO v_LivreId
    FROM Emprunts
    WHERE Id = p_EmpruntId;

    IF v_LivreId IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Emprunt introuvable.';
    END IF;

    UPDATE Emprunts
    SET DateRetourReelle = p_DateRetourReelle
    WHERE Id = p_EmpruntId;

    UPDATE Livres
    SET EstEmprunte = 0,
        DateModification = NOW()
    WHERE Id = v_LivreId;

    SELECT e.Id AS EmpruntId,
           e.LivreId,
           l.Titre AS LivreTitre,
           e.ClientId,
           c.Nom,
           c.Prenom,
           e.DateRetrait,
           e.DateRetourPrevue,
           e.DateRetourReelle
    FROM Emprunts e
    INNER JOIN Livres l ON l.Id = e.LivreId
    INNER JOIN Clients c ON c.Id = e.ClientId
    WHERE e.Id = p_EmpruntId;
END $$

DROP PROCEDURE IF EXISTS PS_Emprunts_GetActifs $$
CREATE PROCEDURE PS_Emprunts_GetActifs ()
BEGIN
    SELECT e.Id AS EmpruntId,
           e.LivreId,
           l.Titre AS LivreTitre,
           e.ClientId,
           c.Nom,
           c.Prenom,
           e.DateRetrait,
           e.DateRetourPrevue
    FROM Emprunts e
    INNER JOIN Livres l ON l.Id = e.LivreId
    INNER JOIN Clients c ON c.Id = e.ClientId
    WHERE e.DateRetourReelle IS NULL
    ORDER BY e.DateRetrait DESC;
END $$

DELIMITER ;
