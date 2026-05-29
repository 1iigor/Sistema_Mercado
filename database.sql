
CREATE DATABASE supermercado;
USE supermercado;

CREATE TABLE produtos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100),
    categoria VARCHAR(100),
    estoque INT,
    preco DECIMAL(10,2),
    dataCadastro DATE
);
