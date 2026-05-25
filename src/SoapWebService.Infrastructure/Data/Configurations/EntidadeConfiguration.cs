using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SoapWebService.Domain.Entities;

namespace SoapWebService.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração do mapeamento da Entidade para o banco de dados PostgreSQL.
///
/// Convenção adotada: snake_case para nomes de tabelas e colunas
/// (padrão amplamente usado com Postgres).
///
/// TODO: Ajustar nome da tabela, colunas e relacionamentos
/// conforme o modelo de dados definido.
/// </summary>
public class EntidadeConfiguration : IEntityTypeConfiguration<Entidade>
{
    public void Configure(EntityTypeBuilder<Entidade> builder)
    {
        // TODO: Ajustar nome da tabela (snake_case é convenção no Postgres)
        builder.ToTable("entidades");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .IsRequired()
            .ValueGeneratedNever(); // Guid gerado pela entidade, não pelo banco

        // TODO: Configurar demais colunas
        // builder.Property(e => e.ClienteId)
        //     .HasColumnName("cliente_id")
        //     .IsRequired()
        //     .HasMaxLength(50);

        // builder.Property(e => e.Valor)
        //     .HasColumnName("valor")
        //     .IsRequired()
        //     .HasPrecision(18, 2);

        // builder.Property(e => e.DataCriacao)
        //     .HasColumnName("data_criacao")
        //     .IsRequired();

        // TODO: Índices se necessário
        // builder.HasIndex(e => e.ClienteId)
        //     .HasDatabaseName("ix_entidades_cliente_id");
    }
}
