use GarageNearMe

CREATE TABLE [dbo].[GarageDetails](
	[ID] [int] primary key identity(1,1),
	[Name] [nvarchar](100) NULL,
	[Type] [nvarchar](50) NULL,
	[Address] [nvarchar](500) NULL,
	[pincode] [int] NULL,
	[TwitterLink] [nvarchar](500) NULL,
	[FacebookLink] [nvarchar](500) NULL,
	[LinkedInLink] [nvarchar](500) NULL,
	[InstagramLink] [nvarchar](500) NULL,
	[CreatedBy] [nvarchar](50) NULL,
	[CreatedOn] [datetime] NULL
)
 --drop table GarageDetails
 --truncate table GarageDetails
 --delete from GarageDetails where id=1
select * from GarageDetails
--update GarageDetails set FacebookLink ='https://www.facebook.com/valku.bade.1?mibextid=LQQJ4d'

--create or alter proc addNewGarage --addNewGarage 'som','bhalekar','karjat',410201,'twitter','FB','Linkedin','Insta','Som111','10/12/2023'

	@Name nvarchar(100) ,
	@Type nvarchar(50) ,
	@Address nvarchar(500) ,
	@pincode int ,
	@TwitterLink nvarchar(100) ,
	@FacebookLink nvarchar(100) ,
	@LinkedInLink nvarchar(100) ,
	@InstagramLink nvarchar(100),
	@CreatedBy nvarchar(50),
	@CreatedOn datetime
as 
insert into GarageDetails values(
	@Name,
	@Type,
	@Address ,
	@pincode,
	@TwitterLink,
	@FacebookLink,
	@LinkedInLink,
	@InstagramLink,
	@CreatedBy,
	@CreatedOn
)
select Scope_Identity()


--create or alter proc getGarageDetails
as
select * from GarageDetails with(nolock)


--create or alter proc getGarageDetailsByID
@ID int
as
select * from GarageDetails with(nolock)
where ID=@ID


create table UserDetails(
ID int primary key identity(1,1),
UserName nvarchar(20),
emailID nvarchar(100),
[Password] nvarchar(20)
)

insert into UserDetails values('admin','admin@gmail.com','admin123')