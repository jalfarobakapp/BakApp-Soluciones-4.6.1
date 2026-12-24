SET NOCOUNT ON;

------------------------------------------------------------
-- 1. PARAMETROS GENERALES
------------------------------------------------------------

DECLARE
    @CodFuncionario CHAR(3),
    @FechaInicio DATETIME,
    @FechaTermino DATETIME,
    @Mes INT;

SELECT
    @CodFuncionario = 'G03',
    @FechaInicio = '20251201',
    @FechaTermino = '20261231',
    @Mes = 1;


------------------------------------------------------------
-- 2. OBTENER MOVIMIENTOS GAR Y GDI
------------------------------------------------------------

SELECT
    D.KOPRCT AS Codigo,
    D.FEEMLI AS Fecha,

    YEAR(D.FEEMLI) AS Ano,
    MONTH(D.FEEMLI) AS Mes,
    DATEPART(WEEK, D.FEEMLI) AS Semana,

    D.TIDO,

    --------------------------------------------------------
    -- IDENTIFICAR TIPO DE MOVIMIENTO
    --------------------------------------------------------

    CASE
        WHEN D.TIDO = 'GAR' THEN 'GAR_CONSUMO'
        WHEN D.TIDO = 'GDI' THEN 'GDI_CONSUMO'
    END AS TipoMovimiento,

    --------------------------------------------------------
    -- CANTIDAD UNIDAD 1
    -- GAR: INVERTIR SIGNO
    -- GDI: MANTENER SIGNO
    --------------------------------------------------------

    CASE
        WHEN D.TIDO = 'GAR'
            THEN ISNULL(D.CAPRCO1, 0) * -1
        ELSE ISNULL(D.CAPRCO1, 0)
    END AS CantUd1,

    --------------------------------------------------------
    -- CANTIDAD UNIDAD 2
    --------------------------------------------------------

    CASE
        WHEN D.TIDO = 'GAR'
            THEN ISNULL(D.CAPRCO2, 0) * -1
        ELSE ISNULL(D.CAPRCO2, 0)
    END AS CantUd2,

    --------------------------------------------------------
    -- VALOR NETO
    --------------------------------------------------------

    CASE
        WHEN D.TIDO = 'GAR'
            THEN ISNULL(D.VANELI, 0) * -1
        ELSE ISNULL(D.VANELI, 0)
    END AS Valor,

    --------------------------------------------------------
    -- VALOR BRUTO
    --------------------------------------------------------

    CASE
        WHEN D.TIDO = 'GAR'
            THEN ISNULL(D.VABRLI, 0) * -1
        ELSE ISNULL(D.VABRLI, 0)
    END AS ValorB,

    --------------------------------------------------------
    -- IDENTIFICAR ENTIDADES EXCLUIDAS
    --------------------------------------------------------

    CASE
        WHEN EXISTS
        (
            SELECT 1
            FROM BAKAPP_SUPERMERCADO_SPA.dbo.Zw_TblInf_EntExcluidas E
            WHERE E.Funcionario = @CodFuncionario
              AND E.Excluida IN ('V','A','T')
              AND LTRIM(RTRIM(E.Codigo)) =
                  LTRIM(RTRIM(D.ENDO))
              AND LTRIM(RTRIM(E.Sucursal)) =
                  LTRIM(RTRIM(D.SUENDO))
        )
        THEN 1
        ELSE 0
    END AS EntidadExcluida

INTO #Movimientos

FROM MAEDDO D

INNER JOIN MAEEDO H
    ON H.IDMAEEDO = D.IDMAEEDO

       Where 
       D.KOPRCT In #Codigo#  

       #Filtro_Documentos# 
       
       AND D.FEEMLI >= @FechaInicio
       AND D.FEEMLI < DATEADD(DAY, 1, @FechaTermino)

       #Filtro_Entidades_Excluidas#
       #Filtro_Bodega#  
  
     --------------------------------------------------------
    -- CONDICIONES PARA CONSUMOS
    --------------------------------------------------------

    AND
    (
        -- GAR: SOLAMENTE SALIDAS / CONSUMOS
        (
            D.TIDO = 'GAR'
            AND ISNULL(D.NULILG, '') <> ''
        )

        OR

        -- GDI: SOLAMENTE SUBTIDO VACIO
        (
            D.TIDO = 'GDI'
            AND H.SUBTIDO = ''
        )
    ); 

--GROUP BY D.KOPRCT,D.FEEMLI


------------------------------------------------------------
-- 3. CREAR RESUMEN MENSUAL
-- SUMA GAR + GDI
------------------------------------------------------------

SELECT

    YEAR(Fecha) AS Ano,
    MONTH(Fecha) AS Mes,

    --------------------------------------------------------
    -- CANTIDADES GAR + GDI
    -- SIN ENTIDADES EXCLUIDAS
    --------------------------------------------------------

    ROUND(SUM(
        CASE
            WHEN EntidadExcluida = 0
                THEN CantUd1
            ELSE 0
        END
    ), 2) AS Ud1,

    ROUND(SUM(
        CASE
            WHEN EntidadExcluida = 0
                THEN CantUd2
            ELSE 0
        END
    ), 2) AS Ud2,

    --------------------------------------------------------
    -- VALORES GAR + GDI
    -- SIN ENTIDADES EXCLUIDAS
    --------------------------------------------------------

    ROUND(SUM(
        CASE
            WHEN EntidadExcluida = 0
                THEN Valor
            ELSE 0
        END
    ), 0) AS Valor,

    ROUND(SUM(
        CASE
            WHEN EntidadExcluida = 0
                THEN ValorB
            ELSE 0
        END
    ), 0) AS ValorB,

    --------------------------------------------------------
    -- CANTIDADES ENTIDADES EXCLUIDAS
    --------------------------------------------------------

    ROUND(SUM(
        CASE
            WHEN EntidadExcluida = 1
                THEN CantUd1
            ELSE 0
        END
    ), 2) AS Ud1_EE,

    ROUND(SUM(
        CASE
            WHEN EntidadExcluida = 1
                THEN CantUd2
            ELSE 0
        END
    ), 2) AS Ud2_EE,

    --------------------------------------------------------
    -- VALORES ENTIDADES EXCLUIDAS
    --------------------------------------------------------

    ROUND(SUM(
        CASE
            WHEN EntidadExcluida = 1
                THEN Valor
            ELSE 0
        END
    ), 0) AS Valor_EE,

    ROUND(SUM(
        CASE
            WHEN EntidadExcluida = 1
                THEN ValorB
            ELSE 0
        END
    ), 0) AS ValorB_EE

INTO #AcumuladoMensual

FROM #Movimientos

GROUP BY
    YEAR(Fecha),
    MONTH(Fecha);


------------------------------------------------------------
-- 4. GENERAR TODOS LOS MESES DEL PERIODO
------------------------------------------------------------

CREATE TABLE #Meses
(
    Ano INT,
    Mes INT,
    Periodo VARCHAR(50),
    Periodo2 VARCHAR(7)
);

DECLARE
    @Fecha DATETIME,
    @Ano2 INT,
    @Mes2 INT;

-- Comenzar desde el primer dia del mes inicial
SET @Fecha = DATEADD(
    MONTH,
    DATEDIFF(MONTH, 0, @FechaInicio),
    0
);

WHILE @Fecha <= @FechaTermino
BEGIN

    SELECT
        @Ano2 = YEAR(@Fecha),
        @Mes2 = MONTH(@Fecha);

    INSERT INTO #Meses
    (
        Ano,
        Mes,
        Periodo,
        Periodo2
    )
    VALUES
    (
        @Ano2,
        @Mes2,

        DATENAME(MONTH, @Fecha)
        + '-'
        + RTRIM(LTRIM(STR(@Ano2))),

        RTRIM(LTRIM(STR(@Ano2)))
        + '-'
        + RIGHT(
            '0' + RTRIM(LTRIM(STR(@Mes2))),
            2
        )
    );

    SET @Fecha = DATEADD(MONTH, 1, @Fecha);

END;


------------------------------------------------------------
-- 5. CONSOLIDAR RESUMEN MENSUAL
------------------------------------------------------------

SELECT

    M.Ano,
    M.Mes,
    M.Periodo,
    M.Periodo2,

    ISNULL(A.Ud1, 0) AS Ud1,
    ISNULL(A.Ud2, 0) AS Ud2,

    ISNULL(A.Valor, 0) AS Valor,
    ISNULL(A.ValorB, 0) AS ValorB,

    ISNULL(A.Ud1_EE, 0) AS Ud1_EE,
    ISNULL(A.Ud2_EE, 0) AS Ud2_EE,

    ISNULL(A.Valor_EE, 0) AS Valor_EE,
    ISNULL(A.ValorB_EE, 0) AS ValorB_EE

INTO #ResumenMensual

FROM #Meses M

LEFT JOIN #AcumuladoMensual A
    ON A.Ano = M.Ano
    AND A.Mes = M.Mes;


------------------------------------------------------------
-- 6. CREAR RESUMEN SEMANAL
-- GAR + GDI AGRUPADOS POR SEMANA
------------------------------------------------------------

SELECT

    YEAR(Fecha) AS Ano,
    MONTH(Fecha) AS Mes,
    Semana,

    ROUND(SUM(
        CASE
            WHEN EntidadExcluida = 0
                THEN CantUd1
            ELSE 0
        END
    ), 2) AS Ud1,

    ROUND(SUM(
        CASE
            WHEN EntidadExcluida = 0
                THEN CantUd2
            ELSE 0
        END
    ), 2) AS Ud2

INTO #ResumenSemanal

FROM #Movimientos

GROUP BY
    YEAR(Fecha),
    MONTH(Fecha),
    Semana;


------------------------------------------------------------
-- 7. RESULTADO 1
-- RESUMEN MENSUAL
-- ULTIMOS 8 MESES
------------------------------------------------------------

SELECT TOP 8

    Periodo,
    Periodo2,

    Ano,
    Mes,

    Ud1,
    Ud2,

    --------------------------------------------------------
    -- PRECIOS UNITARIOS
    -- PENDIENTES DE DEFINIR SU ORIGEN
    --------------------------------------------------------

	-- VALORES UNITARIOS
	CAST(0 AS DECIMAL(18,2)) AS ValorUnit,
	CAST(0 AS DECIMAL(18,2)) AS ValorUnitB,

	-- VALORES TOTALES
	ISNULL(Valor, 0) AS Valor,
	ISNULL(ValorB, 0) AS ValorB,

    --------------------------------------------------------
    -- ENTIDADES EXCLUIDAS
    --------------------------------------------------------

    Ud1_EE,
    Ud2_EE,

	CAST(0 AS DECIMAL(18,2)) AS ValorUnit_EE,
	CAST(0 AS DECIMAL(18,2)) AS ValorUnitB_EE,

	ISNULL(Valor_EE, 0) AS Valor_EE,
	ISNULL(ValorB_EE, 0) AS ValorB_EE

FROM #ResumenMensual

ORDER BY
    Ano DESC,
    Mes DESC;


------------------------------------------------------------
-- 8. RESULTADO 2
-- RESUMEN SEMANAL
-- PRIMERAS 8 SEMANAS CON MOVIMIENTOS
------------------------------------------------------------

SELECT TOP 8

    S.Semana,

    S.Ud1,
    S.Ud2,

    M.Periodo

FROM #ResumenSemanal S

INNER JOIN #Meses M
    ON M.Ano = S.Ano
    AND M.Mes = S.Mes

ORDER BY
    S.Ano,
    S.Mes,
    S.Semana;


------------------------------------------------------------
-- 9. RESULTADO 3
-- RESUMEN MENSUAL HISTORICO
------------------------------------------------------------

SELECT

    Ano,
    Mes,
    Periodo,

    Ud1,
    Ud2,

    CAST(0 AS DECIMAL(18,2)) AS ValorUnit,
    CAST(0 AS DECIMAL(18,2)) AS ValorUnitB,

	ISNULL(Valor, 0) AS Valor,
	ISNULL(ValorB, 0) AS ValorB

FROM #ResumenMensual

ORDER BY
    Ano,
    Mes;


------------------------------------------------------------
-- 10. ELIMINAR TABLAS TEMPORALES
------------------------------------------------------------

DROP TABLE #Movimientos;
DROP TABLE #AcumuladoMensual;
DROP TABLE #Meses;
DROP TABLE #ResumenMensual;
DROP TABLE #ResumenSemanal;