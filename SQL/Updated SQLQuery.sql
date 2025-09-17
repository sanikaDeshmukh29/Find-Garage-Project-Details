USE [GarageNearMe]
GO

/****** Object:  Table [dbo].[GarageDetails]    Script Date: 3/1/2024 9:15:15 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[GarageDetails](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NULL,
	[Type] [nvarchar](50) NULL,
	[Address] [nvarchar](500) NULL,
	[pincode] [int] NULL,
	[TwitterLink] [nvarchar](500) NULL,
	[FacebookLink] [nvarchar](500) NULL,
	[LinkedInLink] [nvarchar](500) NULL,
	[InstagramLink] [nvarchar](500) NULL,
	[CreatedBy] [nvarchar](50) NULL,
	[CreatedOn] [datetime] NULL,
	[MobileNumber] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

-----------------------------------------------------------------------------------------------------

USE [GarageNearMe]
GO

/****** Object:  Table [dbo].[UserDetails]    Script Date: 3/1/2024 9:15:28 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[UserDetails](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [nvarchar](20) NULL,
	[emailID] [nvarchar](100) NULL,
	[Password] [nvarchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

-----------------------------------------------------------------------------------------------------
USE [GarageNearMe]
GO

/****** Object:  StoredProcedure [dbo].[addNewGarage]    Script Date: 3/1/2024 9:16:04 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE   proc [dbo].[addNewGarage] --addNewGarage 'som','bhalekar','karjat',410201,'twitter','FB','Linkedin','Insta','Som111','10/12/2023','8888999900'

	@Name nvarchar(100) ,
	@Type nvarchar(50) ,
	@Address nvarchar(500) ,
	@pincode int ,
	@MobileNumber int,
	@TwitterLink nvarchar(100)=null ,
	@FacebookLink nvarchar(100)=null ,
	@LinkedInLink nvarchar(100)=null ,
	@InstagramLink nvarchar(100)=null,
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
	@CreatedOn,
	@MobileNumber
)
select Scope_Identity()
GO


-----------------------------------------------------------------------------------------------------
USE [GarageNearMe]
GO

/****** Object:  StoredProcedure [dbo].[getGarageDetails]    Script Date: 3/1/2024 9:16:12 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


create   proc [dbo].[getGarageDetails]
as
select * from GarageDetails with(nolock)
GO


-----------------------------------------------------------------------------------------------------
USE [GarageNearMe]
GO

/****** Object:  StoredProcedure [dbo].[getGarageDetailsByID]    Script Date: 3/1/2024 9:16:29 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



create   proc [dbo].[getGarageDetailsByID]
@ID int
as
select * from GarageDetails with(nolock)
where ID=@ID
GO


-----------------------------------------------------------------------------------------------------
USE [GarageNearMe]
GO

/****** Object:  StoredProcedure [dbo].[getGarageDetailsByPincode]    Script Date: 3/1/2024 9:16:46 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[getGarageDetailsByPincode]  
    @pincode INT
AS  
BEGIN
    DECLARE @pin NVARCHAR(10)
    SET @pin = '%' + CAST(@pincode AS NVARCHAR(10)) + '%'

    SELECT *
    FROM GarageDetails WITH (NOLOCK)
    WHERE CAST(pincode AS NVARCHAR(10)) LIKE @pin
END
GO


-----------------------------------------------------------------------------------------------------
USE [GarageNearMe]
GO

/****** Object:  StoredProcedure [dbo].[updateGarage]    Script Date: 3/1/2024 9:16:55 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE proc [dbo].[updateGarage] 
	@id int,
	@Name nvarchar(100) ,
	@Type nvarchar(50) ,
	@Address nvarchar(500) ,
	@pincode int ,
	@MobileNumber int ,
	@TwitterLink nvarchar(100)=null ,
	@FacebookLink nvarchar(100)=null ,
	@LinkedInLink nvarchar(100)=null ,
	@InstagramLink nvarchar(100)=null 
as 
begin
update GarageDetails set 
	Name=@Name,
	Type=@Type,
	Address=@Address ,
	pincode=@pincode,
	TwitterLink=@TwitterLink,
	FacebookLink=@FacebookLink,
	LinkedInLink=@LinkedInLink,
	InstagramLink=@InstagramLink,
	MobileNumber=@MobileNumber
	where ID=@id
end
GO


-----------------------------------------------------------------------------------------------------

-----------------------------------------------------------------------------------------------------

-----------------------------------------------------------------------------------------------------