if not exists(select * from sys.columns where Name = N'Peso' and Object_ID = Object_ID(N'envio_material'))
begin
   alter table envio_material add [Peso] [bigint]  NULL
end

GO

