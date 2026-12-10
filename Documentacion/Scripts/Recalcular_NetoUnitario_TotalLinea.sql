

select round((precio- ((precio*dto)/100) - ((precio*dto2)/100) - ((precio*dto3)/100)),2) as NetoUni, round(((precio- ((precio*dto)/100) - ((precio*dto2)/100) - ((precio*dto3)/100)) * Unidades),2) as TotalL, * from [00012020DETALLE_ALBARANES] ORDER BY NUMERO DESC
-------------------------------------------------------------------------

--CORREGIR CALCULO.
--select (precio-((precio*dto)/100))- *dto)/100, round(((precio- ((precio*dto)/100) - ((precio*dto2)/100) - ((precio*dto3)/100)) * Unidades),2) as TotalL, * from [00012020DETALLE_ALBARANES] ORDER BY NUMERO DESC

--select id, (precio-((precio*dto)/100)) - ((((precio-((precio*dto)/100))*dto2)/100)) - (((((precio-((precio*dto)/100))*dto2)/100)))   as tt from [00012020DETALLE_ALBARANES] order by Numero desc



---- FORMULA CPORRECTA-------------------------------------
--Imp1=(precio-((precio*dto)/100))
--Imp2=(Imp1-((Imp1*dto2)/100))
---- ((precio-((precio*dto)/100))- (((precio-((precio*dto)/100))*dto2)/100))
--Imp3=(Imp2-((Imp2*dto2)/100))
---- (((precio-((precio*dto)/100))- (((precio-((precio*dto)/100))*dto2)/100))- ((((precio-((precio*dto)/100))- (((precio-((precio*dto)/100))*dto2)/100))*dto3)/100))

--[DETALLE_ALBARANES]

select id, round((precio-((precio*dto)/100)),2) as i1, round(((precio-((precio*dto)/100))- (((precio-((precio*dto)/100))*dto2)/100)),2) as i2,round((((precio-((precio*dto)/100))-(((precio-((precio*dto)/100))*dto2)/100))-((((precio-((precio*dto)/100))-(((precio-((precio*dto)/100))*dto2)/100))*dto3)/100)),2) as i3 from [00012020DETALLE_ALBARANES] order by id
select id, round((((precio-((precio*dto)/100))-(((precio-((precio*dto)/100))*dto2)/100))-((((precio-((precio*dto)/100))-(((precio-((precio*dto)/100))*dto2)/100))*dto3)/100)),2) as i3 from [00012020DETALLE_ALBARANES] order by id


