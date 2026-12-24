/*
    TABLAS DE BAKAPP_DEMONIO2

    1. Reemplazar #Base# por el nombre de la base de datos de BAKAPP (no la de Random).
    2. Ejecutar primero en una base de prueba.

    Se puede ejecutar mas de una vez: solo crea lo que falta.
    No modifica ninguna tabla existente.
*/
USE [#Base#]

-- Una fila por equipo y tarea: configuracion propia, ordenes del panel y pulsos
IF OBJECT_ID('dbo.Zw_Demonio2_Tareas') IS NULL
CREATE TABLE [dbo].[Zw_Demonio2_Tareas](
	[Id]					[int] IDENTITY(1,1) NOT NULL,
	[NombreEquipo]			[varchar](50)	NOT NULL,
	[Tarea]					[varchar](30)	NOT NULL,
	[Activa]				[bit]			NOT NULL DEFAULT (0),
	[Pausada]				[bit]			NOT NULL DEFAULT (0),
	[Orden]					[varchar](20)	NOT NULL DEFAULT (''),
	[Id_Programacion]		[int]			NOT NULL DEFAULT (0),
	[ImprimirSiempre]		[bit]			NOT NULL DEFAULT (0),
	[MaxSinRetener]			[int]			NOT NULL DEFAULT (10),
	[MaxReintentos]			[int]			NOT NULL DEFAULT (3),
	[MinutosReintento]		[int]			NOT NULL DEFAULT (1),
	[MinutosRecordatorio]	[int]			NOT NULL DEFAULT (10),
	[FirmarDTE]				[bit]			NOT NULL DEFAULT (0),
	[Estado]				[varchar](20)	NOT NULL DEFAULT (''),
	[Detalle]				[varchar](500)	NOT NULL DEFAULT (''),
	[PulsoPrograma]			[datetime]		NULL,
	[PulsoMotor]			[datetime]		NULL,
	[FechaInicio]			[datetime]		NULL,
	[UltimaVuelta]			[datetime]		NULL,
	[Pid]					[int]			NOT NULL DEFAULT (0),
	[Version]				[varchar](30)	NOT NULL DEFAULT (''),
	CONSTRAINT [PK_Zw_Demonio2_Tareas] PRIMARY KEY CLUSTERED ([NombreEquipo] ASC, [Tarea] ASC)
)

-- Monitor de sucesos
IF OBJECT_ID('dbo.Zw_Demonio2_Sucesos') IS NULL
CREATE TABLE [dbo].[Zw_Demonio2_Sucesos](
	[Id]					[int] IDENTITY(1,1) NOT NULL,
	[Fecha]					[datetime]		NOT NULL DEFAULT (GETDATE()),
	[NombreEquipo]			[varchar](50)	NOT NULL,
	[Tarea]					[varchar](30)	NOT NULL,
	[Nivel]					[varchar](10)	NOT NULL,
	[Suceso]				[varchar](1000)	NOT NULL,
	[Usuario]				[varchar](60)	NOT NULL DEFAULT (''),
	CONSTRAINT [PK_Zw_Demonio2_Sucesos] PRIMARY KEY CLUSTERED ([Id] ASC),
	INDEX [IX_Zw_Demonio2_Sucesos] NONCLUSTERED ([NombreEquipo], [Tarea], [Id])
)

-- Avance de cada documento de la cola: evita imprimir dos veces
IF OBJECT_ID('dbo.Zw_Demonio2_Impresion') IS NULL
CREATE TABLE [dbo].[Zw_Demonio2_Impresion](
	[Id_Cola]				[int]			NOT NULL,
	[NombreEquipo]			[varchar](50)	NOT NULL,
	[Estado]				[varchar](15)	NOT NULL,	-- IMPRIMIENDO, IMPRESO, REINTENTO, RETENIDO
	[Intentos]				[int]			NOT NULL DEFAULT (0),
	[ProximoIntento]		[datetime]		NULL,
	[Fecha]					[datetime]		NOT NULL DEFAULT (GETDATE()),
	CONSTRAINT [PK_Zw_Demonio2_Impresion] PRIMARY KEY CLUSTERED ([Id_Cola] ASC),
	INDEX [IX_Zw_Demonio2_Impresion] NONCLUSTERED ([NombreEquipo], [Estado])
)

-- Documentos que esperan la decision de una persona
IF OBJECT_ID('dbo.Zw_Demonio2_Retenidos') IS NULL
CREATE TABLE [dbo].[Zw_Demonio2_Retenidos](
	[Id_Cola]				[int]			NOT NULL,
	[NombreEquipo]			[varchar](50)	NOT NULL,
	[Tido]					[char](3)		NOT NULL,
	[Nudo]					[varchar](10)	NOT NULL,
	[Idmaeedo]				[varchar](10)	NOT NULL,
	[Tipo]					[varchar](10)	NOT NULL,	-- COLA, DUDOSO, ERROR
	[Motivo]				[varchar](500)	NOT NULL DEFAULT (''),
	[Estado]				[char](1)		NOT NULL,	-- R retenido, A autorizado, I impreso, D descartado
	[FechaRetencion]		[datetime]		NOT NULL DEFAULT (GETDATE()),
	[FechaDecision]			[datetime]		NULL,
	[UsuarioDecision]		[varchar](60)	NOT NULL DEFAULT (''),
	CONSTRAINT [PK_Zw_Demonio2_Retenidos] PRIMARY KEY CLUSTERED ([Id_Cola] ASC),
	INDEX [IX_Zw_Demonio2_Retenidos] NONCLUSTERED ([NombreEquipo], [Estado])
)
