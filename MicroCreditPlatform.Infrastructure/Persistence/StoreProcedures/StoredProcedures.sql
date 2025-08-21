
USE [MicroCreditPlatform]
GO

CREATE OR ALTER PROCEDURE [dbo].[CalculateCreditLimit]
    @MonthlyIncome DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @ErrorMessage NVARCHAR(4000);
    DECLARE @CreditLimit DECIMAL(18,2);
    
    BEGIN TRY
        IF @MonthlyIncome IS NULL
        BEGIN
            SET @ErrorMessage = 'Monthly income cannot be NULL';
            THROW 50001, @ErrorMessage, 1;
        END
        
        IF @MonthlyIncome < 0
        BEGIN
            SET @ErrorMessage = 'Monthly income cannot be negative';
            THROW 50002, @ErrorMessage, 1;
        END
        
        
        IF @MonthlyIncome = 0
            SET @CreditLimit = 0;
        ELSE IF @MonthlyIncome <= 1000
            SET @CreditLimit = 1000;
        ELSE IF @MonthlyIncome <= 2000
            SET @CreditLimit = 2000;
        ELSE
            SET @CreditLimit = 5000;
            
        SELECT @CreditLimit AS CreditLimit;
        
    END TRY
    BEGIN CATCH
        -- Handle errors
        SET @ErrorMessage = ERROR_MESSAGE();
        THROW 50000, @ErrorMessage, 1;
    END CATCH
END
GO


