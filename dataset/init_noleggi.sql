USE Biblioteca;
GO

DROP TABLE IF EXISTS dbo.Noleggi;

-- Tabella dbo.Noleggi 

CREATE TABLE dbo.Noleggi (
	IdNoleggio        INT             IDENTITY(1,1) NOT NULL,
	IdUtente          INT             NOT NULL,
	IdLibro           INT             NOT NULL,
	DataInizio        datetime        NOT NULL,
	DataRestituzionePrevista datetime NOT NULL,
	DataRestituzione  datetime        NULL,
    CONSTRAINT PK_Noleggi PRIMARY KEY (IdNoleggio),
    CONSTRAINT CK_DataInizioFine CHECK (DataInizio <= DataRestituzione)
);
GO

ALTER TABLE dbo.Noleggi WITH CHECK ADD CONSTRAINT FK_Noleggi_Libri FOREIGN KEY(IdLibro) REFERENCES dbo.Libri (IdLibro)
GO

ALTER TABLE dbo.Noleggi CHECK CONSTRAINT FK_Noleggi_Libri
GO

ALTER TABLE dbo.Noleggi WITH CHECK ADD CONSTRAINT FK_Noleggi_Utenti FOREIGN KEY(IdUtente) REFERENCES dbo.Utenti (IdUtente)
GO

ALTER TABLE dbo.Noleggi CHECK CONSTRAINT FK_Noleggi_Utenti
GO

CREATE TRIGGER trg_Max3NoleggiSovrapposti
ON Noleggi
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM Noleggi n1
        INNER JOIN inserted i ON n1.IdUtente = i.IdUtente
        INNER JOIN Noleggi n2 ON n1.IdUtente = n2.IdUtente
        WHERE n1.DataInizio < n2.DataRestituzione
          AND n1.DataRestituzione > n2.DataInizio
        GROUP BY n1.IdNoleggio, n1.IdUtente
        HAVING COUNT(*) > 3
    )
    BEGIN
        THROW 50002, 'Errore: Superato il limite di 3 noleggi sovrapposti per utente.', 1;
        ROLLBACK TRANSACTION;
    END
END;