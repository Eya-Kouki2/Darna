-- Données d'exemple (locataires, logements, contrats) pour essayer le module.
-- Le script ne fait rien si la table des locataires contient déjà des données.
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;

IF NOT EXISTS (SELECT 1 FROM Tenants)
BEGIN
    INSERT INTO Tenants (FullName) VALUES (N'Amine Trabelsi'), (N'Sarra Ben Ali');
    INSERT INTO Properties (Name, Address) VALUES (N'Appartement A1', N'Tunis'), (N'Studio B2', N'Ariana');

    INSERT INTO Contracts (TenantId, PropertyId, StartDate, MonthlyRent, DepositAmount, PaymentDueDay)
    SELECT t.Id, p.Id, '2026-11-01', 800, 1600, 5
    FROM Tenants t, Properties p
    WHERE t.FullName = N'Amine Trabelsi' AND p.Name = N'Appartement A1';

    INSERT INTO Contracts (TenantId, PropertyId, StartDate, MonthlyRent, DepositAmount, PaymentDueDay)
    SELECT t.Id, p.Id, '2026-12-01', 550, 1100, 5
    FROM Tenants t, Properties p
    WHERE t.FullName = N'Sarra Ben Ali' AND p.Name = N'Studio B2';
END
