create database ExpenseTracker;
use ExpenseTracker;
create table expenses(

Id int auto_increment primary key,
Title varchar(70),
Category varchar(70),
Amount decimal(10,2),
date DateTime
);