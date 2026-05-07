-- CREACIÓN DE BD 
CREATE DATABASE BD_20253469; 

-- HACER USO DE BD 
USE BD_20253469; 

-- CREAR TABLA <PARTICIPANTES>
CREATE TABLE Participantes (
Codigo VARCHAR(25) NOT NULL, 
Nombres VARCHAR(25), 
Apellidos VARCHAR(25), 
Edad INT, 
primary key (Codigo)
);

-- INSERTAR LOS DATOS 
INSERT INTO Participantes
(Codigo, Nombres, Apellidos, Edad) VALUES
('1', 'Alba', 'Castro', 26), 
('2', 'Mario', 'Abarca', 25), 
('3', 'Alberto', 'Granados', 30),
('4', 'Itzel', 'Martinez', 28);


-- CREAR TABLA <USUARIO>
CREATE TABLE Alumno (
CodigoAlumno CHAR(8) NOT NULL,
PrimerNombre VARCHAR(20),
SegundoNombre VARCHAR(20) NOT NULL,
Edad INT,
Direccion VARCHAR(100),
primary key (CodigoAlumno)
);

ALTER TABLE Alumno ADD COLUMN 
PrimerApellido VARCHAR(20) AFTER SegundoNombre;
ALTER TABLE Alumno ADD COLUMN 
SegundoApellido VARCHAR (20) NOT NULL AFTER PrimerApellido;

-- CREAR TABLA <MATERIA>
CREATE TABLE Materia (
CodigoMateria CHAR(5) NOT NULL,
NombreMateria VARCHAR(25),
UV INT,
Prerequisitos VARCHAR(150),
primary key (CodigoMateria)
);


