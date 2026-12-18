DECLARE 
@Empresa Char(2) = '#Empresa#',
@Fecha1 Date = '#FechaInicio#',
@Fecha2 Date = '#FechaTermino#',
@CodFuncionario Char(3) = '#Funcionario#'


SELECT
    CAST('' AS VARCHAR(20)) AS Codigo_Nodo_Madre,
    D.TIDO,
    D.NUDO,
    D.FEEMLI,
    D.KOPRCT AS Codigo,
    YEAR(D.FEEMLI) AS Año,
    MONTH(D.FEEMLI) AS Mes,

    -- Cantidad Unidad 1
    ROUND(SUM(
        CASE
            -- Notas de crédito y GAR
            WHEN D.TIDO IN (
                'NCE','NCV','NCX','NCZ','NEV','GAR'
            )
            THEN D.CAPRCO1 * -1

            -- Guías de despacho
            WHEN D.TIDO IN ('GDV','GDP')
            THEN D.CAPRCO1 - D.CAPREX1

            -- Resto de documentos, incluyendo GDI
            ELSE D.CAPRCO1
        END
    ),2) AS CantUd1,

    -- Cantidad Unidad 2
    ROUND(SUM(
        CASE
            -- Notas de crédito y GAR
            WHEN D.TIDO IN (
                'NCE','NCV','NCX','NCZ','NEV','GAR'
            )
            THEN D.CAPRCO2 * -1

            -- Guías de despacho
            WHEN D.TIDO IN ('GDV','GDP')
            THEN D.CAPRCO2 - D.CAPREX2

            -- Resto de documentos, incluyendo GDI
            ELSE D.CAPRCO2
        END
    ),2) AS CantUd2
			Into #Paso
       FROM MAEDDO D WITH (NOLOCK)

       WHERE D.EMPRESA= @Empresa AND D.FEEMLI BETWEEN @Fecha1 And @Fecha2

       #Filtro_Documentos# 
	   #Filtro_Bodega#
	   #Filtro_Codigo#
       
       AND D.LILG IN ('SI','GR')  

       #Filtro_EspecialGDI#
	   #Entidades_Excluidas#
            
GROUP BY D.SULIDO,D.BOSULIDO,D.KOPRCT,D.TIDO,D.NUDO,D.FEEMLI  

Update #TablaPaso# Set #Campo_SumTotalQtyUd1# = Isnull((Select Sum(CantUd1) From #Paso Z2 Where Z2.Codigo = Z1.Codigo),0),
                       #Campo_SumTotalQtyUd2# = Isnull((Select Sum(CantUd2) From #Paso Z2 Where Z2.Codigo = Z1.Codigo),0)
From #TablaPaso# Z1

Drop table #Paso


