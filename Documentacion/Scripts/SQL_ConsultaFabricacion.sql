--FECHA_OF
--(select FechaOF from [00012020CABECERA_OF] where NumeroOF=e.NumeroOF) AS FechaOF
--TIPO_OF
--(select TipoOF from [00012020CABECERA_OF] WHERE NumeroOF=E.NumeroOF) as TipoOF

select isnull((select Descripcion from [00012020ARTICULOS] where Referencia=e.Referencia),'') as descrii, * from [0001EMISORES] e WHERE NSerie='FRHE20080520004'
select isnull((select Descripcion from [00012020ARTICULOS] where Referencia=e.Referencia),'') as descrii, * from [0001CARENADOS] e WHERE NSerie='FRHE20080520004'
SELECT * FROM [0001VENDEDORES]
--select (select FechaOF from [00012020CABECERA_OF] where NumeroOF=e.NumeroOF) AS FechaOF,(select TipoOF from [00012020CABECERA_OF] WHERE NumeroOF=E.NumeroOF) as TipoOF, * from [0001CARENADOS] e WHERE NSerie='FRHE20080520004'