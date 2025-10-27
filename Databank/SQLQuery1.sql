drop database if exists ficha;
create database ficha;
use ficha;
create table tb_usuarios (
cpf varchar(14) not null primary key,
nome varchar(100),
nome_usuario varchar(50),
email varchar(100),
telefone varchar(21),
senha varchar(30),
);

create table tb_admins(
cpf varchar(14) not null primary key,
nome_usuario varchar(50),
email varchar(100),
senha varchar(30),
foreign key(cpf) references tb_usuarios(cpf),
foreign key(nome_usuario) references tb_usuarios(nome_usuario),
foreign key(email) references tb_usuarios(email),
foreign key(senha) references tb_usuarios(senha)
);

select * from tb_usuarios;
select * from tb_admins;

use ficha;

                  SELECT
                    tb_admins.isbn,
                    tb_usuarios.nome,
                    tb_admins.txt_titulo,
                    tb_admins.data_devolucao,
                    tb_admins.data_entrega
                FROM tb_admins
                INNER JOIN tb_usuarios
                    ON tb_admins.id_usuario = tb_usuarios.id_leitor
                INNER JOIN tb_admins
                    ON tb_admins.id_livro = tb_admins.id_livro