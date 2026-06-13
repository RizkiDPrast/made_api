
            drop trigger TRG_UPDATE_CLIENT_PET_COUNT_AFTER_INS;
            drop trigger TRG_UPDATE_CLIENT_PET_COUNT_BEFORE_DEL;
            drop trigger TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_INSERT;
            drop trigger TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_UPDATE;
            drop trigger TRG_UPDATE_CLIENT_TOTAL_SALES_BEFORE_DELETE;
            


    CREATE TRIGGER TRG_UPDATE_CLIENT_PET_COUNT_AFTER_INS
AFTER insert
ON patient FOR EACH row
begin 
	update client set TotalPets = (select ifnull(count(1),0) from patient where clientId = new.ClientId) where id = new.ClientId;
end;
CREATE TRIGGER TRG_UPDATE_CLIENT_PET_COUNT_AFTER_DEL
after DELETE
ON patient FOR EACH row
begin 
	update client set TotalPets = (select ifnull(count(1),0) from patient where clientId = old.ClientId) where id = old.ClientId;
end;



    CREATE TRIGGER TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_INSERT
after insert
ON sale FOR EACH row
begin 
	update client set TotalSales = (select ifnull(sum(TotalPayment),0) from sale where clientId = new.ClientId) where id = new.ClientId;
end;

CREATE TRIGGER TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_UPDATE
after update
ON sale FOR EACH row
begin 
	update client set TotalSales = (select ifnull(sum(TotalPayment),0) from sale where clientId = new.ClientId)  where id = new.ClientId;
end;

CREATE TRIGGER TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_DELETE
after delete
ON sale FOR EACH row
begin 
	update client set TotalSales = (select ifnull(sum(TotalPayment),0) from sale where clientId = old.ClientId) where id = old.ClientId;
end;




update client c set TotalPets = (select ifnull(count(1),0) from patient where clientId = c.Id)



update client c set TotalSales = (select ifnull(sum(TotalPayment),0) from sale where clientId = c.Id)


INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20231014224816_updateTrigger', '3.1.10');

