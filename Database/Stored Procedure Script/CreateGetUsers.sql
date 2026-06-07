USE [LoginDB]
GO

/****** Object:  StoredProcedure [dbo].[GetUsers]    Script Date: 06-06-2026 18:47:30 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[GetUsers]
(
	@UserName VARCHAR(50) = NULL,
	@UserPassword VARCHAR(50) = NULL,
	@IsUserExist BIT OUTPUT
)
AS
BEGIN
	SET NOCOUNT ON;
	IF EXISTS(SELECT 1 FROM Users WHERE UserName = @UserName AND Password = @UserPassword)
		SET @IsUserExist = 1;
	ELSE
		SET @IsUserExist = 0;
END

GO


