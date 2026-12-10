-- CON ESTO SABEMOS LOS PALETS QUE TENEMOS
-- esto para cargar la lista con los distintos palets
select distinct palet from [0001EMISORES] where NPedido='2020001000002' and NDocumento =''
select distinct palet from [0001PRODUCTOS_COMERCIALES] where NPedido='2020001000002' and NDocumento ='' 
select distinct palet from [0001CARENADOS] where NPedido='2020001000002' and NDocumento =''

----------------------------------------------
-- CON ESTO SACAMOS LA MERCANCIA DE CADA PALET
-- hacer esto para cada registro de la lista
-- linea de consignacion con descripcion
select LPedido, NSerie,(select count(nserie) from [0001EMISORES] where NPedido=e.NPedido and LPedido =e.LPedido and NDocumento=e.NDocumento and Palet=e.Palet) as cantidad, (select Descripcion from [00012020DETALLE_PED_CLIENTES] where año=SUBSTRING(e.NPedido,1,4) and Numero= SUBSTRING(e.NPedido,8,6) and Serie=SUBSTRING(e.NPedido,5,3) and Linea =e.LPedido) as descripcion, palet from [0001EMISORES] e where NPedido='2020001000002' and NDocumento ='' and Palet ='1' order by LPedido
select LPedido, NSerie,(select count(nserie) from [0001PRODUCTOS_COMERCIALES] where NPedido=e.NPedido and LPedido =e.LPedido and NDocumento=e.NDocumento and Palet=e.Palet) as cantidad, (select Descripcion from [00012020DETALLE_PED_CLIENTES] where año=SUBSTRING(e.NPedido,1,4) and Numero= SUBSTRING(e.NPedido,8,6) and Serie=SUBSTRING(e.NPedido,5,3) and Linea =e.LPedido) as descripcion, palet from [0001PRODUCTOS_COMERCIALES] e where NPedido='2020001000002' and NDocumento ='' and Palet ='1' order by LPedido
select LPedido, NSerie,(select count(nserie) from [0001CARENADOS] where NPedido=e.NPedido and LPedido =e.LPedido and NDocumento=e.NDocumento and Palet=e.Palet) as cantidad, (select Descripcion from [00012020DETALLE_PED_CLIENTES] where año=SUBSTRING(e.NPedido,1,4) and Numero= SUBSTRING(e.NPedido,8,6) and Serie=SUBSTRING(e.NPedido,5,3) and Linea =e.LPedido) as descripcion, palet from [0001CARENADOS] e where NPedido='2020001000002' and NDocumento ='' and Palet ='1' order by LPedido

--select SUBSTRING(e.NPedido,5,3) from [0001EMISORES] e where NPedido='2020001000002' and NDocumento =''