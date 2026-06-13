-- mssql server
    --create trigger UpdateDepositCode_After_DepositInsert on DepositTransaction
    --             after insert
    --             as
    --            begin
    --             declare @yd as varchar(10);
    --             declare @maxCode as varchar(25)
    --             declare @maxNum as int
    --             declare @newNum as int
    --             declare @prefix as varchar(4)
    --             set @yd = concat('D', right(Datepart(YY,getdate()),2),  right(concat(replicate('0',1), month(getdate())),2))
    --             select @maxCode = max(depositCode) from deposittransaction where left(depositCode,5) = @yd
    --              --set @maxCode = 'D200300019'
    --             if @maxCode is null begin set @maxNum = 0 end
    --             else  begin set @maxNum = substring(@maxCode,6, len(@maxCode)) * 1 end
    --             set @newNum = @maxNum + 1;
    --             set @prefix = replicate('0', case when len(@newNum) > 5 then 0 else 5 - len(@newNum) end)
    --             update deposittransaction set depositCode = concat(@yd,@prefix, @newNum)
    --             where id = (select max(id) from inserted)
    --             --select @maxCode, @maxNum, concat(@yd,@prefix, @newNum)
    --             end;

--        create trigger UpdateReceiptCode_After_SalesInsert on Sales
--                 after insert
--                 as
--                  begin
--                   declare @yd as varchar(10);
--                   declare @maxCode as varchar(25)
--                   declare @maxNum as int
--                   declare @newNum as int
--                   declare @prefix as varchar(4)
--                   set @yd = concat('S', right(Datepart(YY,getdate()),2),  right(concat(replicate('0',1), month(getdate())),2))
--                   select @maxCode = max(receiptCode) from sales where left(receiptCode,5) = @yd
--                   --set @maxCode = 'S2003100000'
--                   if @maxCode is null begin set @maxNum = 0 end
--                   else  begin set @maxNum = substring(@maxCode,6, len(@maxCode)) * 1 end
--                   set @newNum = @maxNum + 1;
--                   set @prefix = replicate('0', case when len(@newNum) > 5 then 0 else 5 - len(@newNum) end)
--                   --select @maxCode, @maxNum, concat(@yd,@prefix, @newNum)
--                   update sales set receiptcode = concat(@yd,@prefix, @newNum)
--                   where id = (select max(id) from inserted)
--                   end;

-- mariadb
delimiter //
create trigger UpdateDepositCode_Before_DepositInsert 
before insert on DepositTransaction for each row
begin
declare yd varchar(10);
declare maxCode varchar(25);
declare maxNum  int;
declare newNum  int;
declare prefix varchar(4);
declare ln int;
set yd = concat('D', right(YEAR(now()),2),  right(concat('0', month(now())),2));
set maxCode = (select max(depositCode) from deposittransaction where left(depositCode,5) = yd);
if (maxCode is null) then 
	set maxNum  = 0;
else  
	set maxNum  = (substring(maxCode,6, length(maxCode)) * 1);
end if;
set newNum  = maxNum  + 1;
if(length(newNum ) > 5) then
set ln = 0;
else
set ln = 5 - length(newNum);
end if;
set prefix = repeat('0', ln);
set new.depositCode = concat(yd,prefix, newNum );
end;
//
delimiter ;


delimiter //
create trigger UpdateReceiptCode_Before_SalesInsert 
before insert on Sale for each row
begin
declare yd varchar(10);
declare maxCode varchar(25);
declare maxNum  int;
declare newNum  int;
declare prefix varchar(4);
declare ln int;
set yd = concat('S', right(YEAR(now()),2),  right(concat('0', month(now())),2));
set maxCode = (select max(ReceiptCode) from Sale where left(ReceiptCode,5) = yd);
if (maxCode is null) then 
	set maxNum  = 0;
else  
	set maxNum  = (substring(maxCode,6, length(maxCode)) * 1);
end if;
set newNum  = maxNum  + 1;
if(length(newNum ) > 5) then
set ln = 0;
else
set ln = 5 - length(newNum);
end if;
set prefix = repeat('0', ln);
set new.ReceiptCode = concat(yd,prefix, newNum );
end;
//
delimiter ;

CREATE TRIGGER TRG_UPDATE_CLIENT_PET_COUNT_AFTER_INS
AFTER insert
ON patient FOR EACH row
begin 
	update client set TotalPets = (select ifnull(count(1),0) from patient where clientId = new.ClientId);
end
