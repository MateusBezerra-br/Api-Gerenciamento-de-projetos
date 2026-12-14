USE  BancoExoApi

CREATE TABLE Projetos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(100) NOT NULL,
    Descricao NVARCHAR(255),
    Status NVARCHAR(50)
);
