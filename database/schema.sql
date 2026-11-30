CREATE DATABASE IF NOT EXISTS gerenciamento_escolar
    CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE gerenciamento_escolar;

CREATE TABLE IF NOT EXISTS Aluno (
    IdAluno        INT AUTO_INCREMENT PRIMARY KEY,
    Matricula      VARCHAR(20)  NOT NULL UNIQUE,
    Nome           VARCHAR(120) NOT NULL,
    DataNascimento DATE         NOT NULL,
    Email          VARCHAR(120) NOT NULL
);

CREATE TABLE IF NOT EXISTS Professor (
    IdProfessor            INT AUTO_INCREMENT PRIMARY KEY,
    IdentificacaoFuncional VARCHAR(20)  NOT NULL UNIQUE,
    Nome                   VARCHAR(120) NOT NULL,
    Email                  VARCHAR(120) NOT NULL,
    AreaAtuacao            VARCHAR(80)  NOT NULL
);

CREATE TABLE IF NOT EXISTS Disciplina (
    IdDisciplina INT AUTO_INCREMENT PRIMARY KEY,
    Codigo       VARCHAR(20)  NOT NULL UNIQUE,
    Nome         VARCHAR(120) NOT NULL,
    CargaHoraria INT          NOT NULL,
    CONSTRAINT ck_carga_horaria CHECK (CargaHoraria >= 0)
);

CREATE TABLE IF NOT EXISTS MatriculaAluno (
    IdAluno      INT NOT NULL,
    IdDisciplina INT NOT NULL,
    PRIMARY KEY (IdAluno, IdDisciplina),
    FOREIGN KEY (IdAluno) REFERENCES Aluno (IdAluno) ON DELETE RESTRICT,
    FOREIGN KEY (IdDisciplina) REFERENCES Disciplina (IdDisciplina) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS VinculoProfessor (
    IdProfessor  INT NOT NULL,
    IdDisciplina INT NOT NULL,
    PRIMARY KEY (IdProfessor, IdDisciplina),
    FOREIGN KEY (IdProfessor) REFERENCES Professor (IdProfessor) ON DELETE RESTRICT,
    FOREIGN KEY (IdDisciplina) REFERENCES Disciplina (IdDisciplina) ON DELETE RESTRICT
);
