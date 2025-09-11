-- Create FormFieldsConfig table with proper primary key
CREATE TABLE [dbo].[FormFieldsConfig](
    [FieldId] [int] IDENTITY(1,1) NOT NULL,
    [FormId] [int] NULL,
    [Label] [nvarchar](200) NOT NULL,
    [FieldName] [nvarchar](200) NOT NULL,
    [FieldType] [nvarchar](50) NOT NULL,
    [IsRequired] [bit] NOT NULL,
    [Placeholder] [nvarchar](200) NULL,
    [OrderIndex] [int] NOT NULL,
    [IsActive] [bit] NOT NULL,
    [CreatedAt] [datetime] NOT NULL,
    [UpdatedAt] [datetime] NULL,
    [CreatedBy] [nvarchar](100) NULL,
    [ModifiedBy] [nvarchar](100) NULL,
    [MaxLength] [int] NULL,
    
    -- Primary Key Constraint
    CONSTRAINT [PK_FormFieldsConfig] PRIMARY KEY CLUSTERED 
    (
        [FieldId] ASC
    ) WITH (
        PAD_INDEX = OFF, 
        STATISTICS_NORECOMPUTE = OFF, 
        IGNORE_DUP_KEY = OFF, 
        ALLOW_ROW_LOCKS = ON, 
        ALLOW_PAGE_LOCKS = ON, 
        OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF
    ) ON [PRIMARY]
) ON [PRIMARY]
GO

-- Optional: Add default constraints for better data integrity
ALTER TABLE [dbo].[FormFieldsConfig]
ADD CONSTRAINT [DF_FormFieldsConfig_IsRequired] DEFAULT (0) FOR [IsRequired]
GO

ALTER TABLE [dbo].[FormFieldsConfig]
ADD CONSTRAINT [DF_FormFieldsConfig_IsActive] DEFAULT (1) FOR [IsActive]
GO

ALTER TABLE [dbo].[FormFieldsConfig]
ADD CONSTRAINT [DF_FormFieldsConfig_CreatedAt] DEFAULT (GETDATE()) FOR [CreatedAt]
GO

ALTER TABLE [dbo].[FormFieldsConfig]
ADD CONSTRAINT [DF_FormFieldsConfig_OrderIndex] DEFAULT (0) FOR [OrderIndex]
GO

-- Add Foreign Key Constraint
ALTER TABLE [dbo].[FormFieldsConfig]
ADD CONSTRAINT [FK_FormFieldsConfig_FieldsConfig] 
FOREIGN KEY ([FormId]) REFERENCES [dbo].[FieldsConfig]([FormId])
GO
