use [master]
go
if exists(select * from sys.databases where name='Transport')
drop database Transport
go
if exists(select * from sys.server_principals where name='MyTrans')
drop login MyTrans
go
use [master]
go
create database Transport
go
use [master]
go
create login MyTrans with password=N'bermot', default_database=[Transport],check_expiration = off
go
use [Transport]
go
create user [userMyTrans] for login [MyTrans]
go
use [Transport]
go
exec sp_addrolemember N'db_owner',N'userMyTrans'
go
use [Transport]
go
create schema [MyTrans] authorization [userMyTrans]
go
create table [MyTrans].[Vehicule](
	[numero] int identity(1,1),
	[id_vehicule] varchar(5) not null,
	[poids] integer not null,
	[nombre_passagers] integer not null,
	constraint [pk_id_vehicule] primary key ([id_vehicule])
)
go
create table [MyTrans].[Train](
	[numero] int identity(1,1),
	[id_train] varchar(5) not null,
	[id_vehicule] varchar(5) not null,
	[nombre_wagons] integer not null,
	constraint [fk_id_veh_train] foreign key ([id_vehicule]) references [MyTrans].[Vehicule]([id_vehicule]),
	constraint [pk_id_train] primary key([id_train])
)
go
create table [MyTrans].[Avion](
	[numero] int identity(1,1),
	[id_avion] varchar(5) not null,
	[id_vehicule] varchar(5) not null,
	[capacite_reservoir] integer not null,
	constraint [fk_id_veh_avion] foreign key ([id_vehicule]) references [MyTrans].[Vehicule]([id_vehicule]),
	constraint [pk_id_avion] primary key([id_avion])
)
go
create table [MyTrans].[Personne](
	[numero] int identity(1,1),
	[id_personne] varchar(6) not null,
	[nom] varchar(25) not null,
	[prenom] varchar(25) not null,
	constraint [pk_id_personne] primary key([id_personne])
)

go
create table [MyTrans].[Passager](
	[numero] int identity(1,1),
	[id_passager] varchar(6) not null,
	[id_personne] varchar(6) not null,
	constraint [fk_id_pers_pass] foreign key ([id_personne]) references [MyTrans].[Personne]([id_personne]),
	constraint [pk_id_passager] primary key([id_passager])
)
go
create table [MyTrans].[Pilote](
	[numero] int identity(1,1),
	[id_pilote] varchar(5) not null,
	[id_personne] varchar(6) not null,
	[permis_train] varchar(10) null,
	[permis_avion] varchar(10) null,
	[date_embauche] date,
	constraint [fk_id_pers_pilote] foreign key ([id_personne]) references [MyTrans].[Personne]([id_personne]),
	constraint [pk_id_pilote] primary key([id_pilote])
)
go
create table [MyTrans].[Destination](
	[numero] int identity(1,1),
	[id_destination] varchar(5),
	libelle_destination varchar(30),
	constraint [pk_id_destination] primary key([id_destination])
)
go 
create table [MyTrans].[Destination_Depart](
	[numero] int identity(1,1),
	[id_destination_depart] varchar(5) not null,
	[id_destination] varchar(5) not null,
	constraint [fk_id_dest_dep] foreign key ([id_destination]) references [MyTrans].[Destination]([id_destination]),
	constraint [pk_id_dest_depart] primary key([id_destination_depart])
)
go
create table [MyTrans].[Destination_Arrivee](
	[numero] int identity(1,1),
	[id_destination_arrivee] varchar(5) not null,
	[id_destination] varchar(5) not null,
	constraint [fk_id_dest_arr] foreign key ([id_destination]) references [MyTrans].[Destination]([id_destination]),
	constraint [pk_id_dest_arrivee] primary key([id_destination_arrivee])
)
go
create table [MyTrans].[Voyage](
	[numero] int identity(1,1),
	[id_voyage] varchar(6) not null,
	[id_vehicule] varchar(5) not null,
	[id_personne] varchar(6) not null,
	[id_destination_depart] varchar(5) not null,
	[id_destination_arrivee] varchar(5) not null,
	[heure_depart] time,
	[duree] integer,
	constraint [fk_id_veh_voy] foreign key ([id_vehicule]) references [MyTrans].[Vehicule]([id_vehicule]),
	constraint [fk_id_pers_voy] foreign key ([id_personne]) references [MyTrans].[Personne]([id_personne]),
	constraint [fk_id_dest_depart] foreign key ([id_destination_depart]) references [MyTrans].[Destination_Depart]([id_destination_depart]),
	constraint [fk_id_dest_arrivee] foreign key ([id_destination_arrivee]) references [MyTrans].[Destination_Arrivee]([id_destination_arrivee]),
	constraint [pk_id_voyage] primary key([id_voyage])
)
create table [MyTrans].[Tarification](
	[numero] int identity(1,1),
	[id_tarification] varchar(5) not null,
	[id_voyage] varchar(6) not null,
	[tarif] float,
	constraint [fk_id_voy_tar] foreign key ([id_voyage]) references [MyTrans].[Voyage]([id_voyage]),
	constraint [pk_tarification] primary key ([id_tarification])
)
go
create table [MyTrans].[ABord](
	[numero] int identity(1,1),
	[id_abord] varchar(5) not null,
	[id_personne]  varchar(6) not null,
	[id_voyage] varchar(6) not null,
	constraint [fk_id_pers_abord] foreign key ([id_personne]) references [MyTrans].[Personne]([id_personne]),
	constraint [pk_id_abord] primary key ([id_abord])
)