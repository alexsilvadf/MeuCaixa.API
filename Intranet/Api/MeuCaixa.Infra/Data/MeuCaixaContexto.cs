using MeuCaixa.Core.Entidade;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace MeuCaixa.Infra.Data;

public class MeuCaixaContexto : DbContext
{
    public MeuCaixaContexto()
    {
    }

    public MeuCaixaContexto(DbContextOptions<MeuCaixaContexto> options) : base(options)
    {
    }

    public DbSet<Perfil> Perfis => Set<Perfil>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();
    public DbSet<ContaFinanceira> ContasFinanceiras => Set<ContaFinanceira>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<CentroCusto> CentrosCusto => Set<CentroCusto>();
    public DbSet<FormaPagamento> FormasPagamento => Set<FormaPagamento>();
    public DbSet<FormaRecebimento> FormasRecebimento => Set<FormaRecebimento>();
    public DbSet<TipoDocumento> TiposDocumento => Set<TipoDocumento>();
    public DbSet<CondicaoPagamento> CondicoesPagamento => Set<CondicaoPagamento>();
    public DbSet<Titulo> Titulos => Set<Titulo>();
    public DbSet<Liquidacao> Liquidacoes => Set<Liquidacao>();
    public DbSet<HistoricoItem> Historicos => Set<HistoricoItem>();
    public DbSet<Movimentacao> Movimentacoes => Set<Movimentacao>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (options.IsConfigured)
        {
            return;
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("MeuCaixa")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=MeuCaixa;Trusted_Connection=True;TrustServerCertificate=True";

        options.UseSqlServer(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Perfil>(e =>
        {
            e.ToTable("Perfis");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            e.Property(x => x.Descricao).HasMaxLength(400);
            e.Property(x => x.Situacao).HasMaxLength(20);
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Nome).HasMaxLength(160).IsRequired();
            e.Property(x => x.Login).HasMaxLength(80).IsRequired();
            e.Property(x => x.Email).HasMaxLength(160).IsRequired();
            e.Property(x => x.SenhaHash).HasMaxLength(500).IsRequired();
            e.Property(x => x.PerfilId).HasMaxLength(64);
            e.Property(x => x.Situacao).HasMaxLength(20);
            e.HasIndex(x => x.Login).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
            e.HasOne(x => x.Perfil).WithMany().HasForeignKey(x => x.PerfilId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("Clientes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            e.Property(x => x.CpfCnpj).HasMaxLength(20).IsRequired();
            e.Property(x => x.LimiteCredito).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Fornecedor>(e =>
        {
            e.ToTable("Fornecedores");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Nome).HasMaxLength(200).IsRequired();
            e.Property(x => x.CpfCnpj).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<ContaFinanceira>(e =>
        {
            e.ToTable("ContasFinanceiras");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            e.Property(x => x.SaldoInicial).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Categoria>(e =>
        {
            e.ToTable("Categorias");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<CentroCusto>(e =>
        {
            e.ToTable("CentrosCusto");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<FormaPagamento>(e =>
        {
            e.ToTable("FormasPagamento");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<FormaRecebimento>(e =>
        {
            e.ToTable("FormasRecebimento");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<TipoDocumento>(e =>
        {
            e.ToTable("TiposDocumento");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<CondicaoPagamento>(e =>
        {
            e.ToTable("CondicoesPagamento");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<Titulo>(e =>
        {
            e.ToTable("Titulos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Tipo).HasMaxLength(20);
            e.Property(x => x.PessoaId).HasMaxLength(64);
            e.Property(x => x.Descricao).HasMaxLength(300);
            e.Property(x => x.NumeroDocumento).HasMaxLength(60);
            e.Property(x => x.ValorOriginal).HasPrecision(18, 2);
            e.Property(x => x.Desconto).HasPrecision(18, 2);
            e.Property(x => x.Juros).HasPrecision(18, 2);
            e.Property(x => x.Multa).HasPrecision(18, 2);
            e.Property(x => x.ValorTotal).HasPrecision(18, 2);
            e.Property(x => x.SaldoAberto).HasPrecision(18, 2);
            e.HasMany(x => x.Liquidacoes).WithOne(x => x.Titulo).HasForeignKey(x => x.TituloId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Historico).WithOne(x => x.Titulo).HasForeignKey(x => x.TituloId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.Tipo);
            e.HasIndex(x => x.PessoaId);
        });

        modelBuilder.Entity<Liquidacao>(e =>
        {
            e.ToTable("Liquidacoes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.TituloId).HasMaxLength(64);
            e.Property(x => x.Valor).HasPrecision(18, 2);
            e.Property(x => x.Desconto).HasPrecision(18, 2);
            e.Property(x => x.Juros).HasPrecision(18, 2);
            e.Property(x => x.Multa).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Movimentacao>(e =>
        {
            e.ToTable("Movimentacoes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.Valor).HasPrecision(18, 2);
            e.HasMany(x => x.Historico).WithOne(x => x.Movimentacao).HasForeignKey(x => x.MovimentacaoId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HistoricoItem>(e =>
        {
            e.ToTable("Historicos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(64);
            e.Property(x => x.TituloId).HasMaxLength(64);
            e.Property(x => x.MovimentacaoId).HasMaxLength(64);
            e.Property(x => x.Valor).HasPrecision(18, 2);
        });

        base.OnModelCreating(modelBuilder);
    }
}
