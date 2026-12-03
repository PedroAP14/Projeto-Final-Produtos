using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Model;
using ProjetoFinal.Model.Enums;

namespace ProjetoFinal.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
            
        }
        
        public DbSet<Produto> TB_PRODUTOS { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produto>().ToTable("TB_PRODUTOS");

            modelBuilder.Entity<Produto>().HasData
            (
                new Produto() {Id = 1, Nome = "Banana-Prata (Kg)", Descricao = "Banana-prata fresca in natura, polpa firme e sabor suave. Vendida por quilo", Preco = 9.87, Quantidade = 10, DataHora_Criacao = new DateTime(2026, 11, 25, 0, 0, 0), Ultima_Atualizacao = new DateTime(2026, 11, 25, 0, 0, 0), TipoCategoria = TipoCategoriaEnum.Alimento},
                new Produto() {Id = 2, Nome = "Suco de Laranja Integral 1L", Descricao = "Suco 100% natural de laranja, sem adição de açúcares ou conservantes", Preco = 12.50, Quantidade = 35, DataHora_Criacao = new DateTime(2026, 11, 25, 0, 0, 0), Ultima_Atualizacao = new DateTime(2026, 11, 25, 0, 0, 0), TipoCategoria = TipoCategoriaEnum.Bebida},
                new Produto() {Id = 3, Nome = "Fone de Ouvido Bluetooth", Descricao = "Fone sem fio intra-auricular com cancelamento de ruído e estojo carregador", Preco = 149.90, Quantidade = 15, DataHora_Criacao = new DateTime(2026, 11, 25, 0, 0, 0), Ultima_Atualizacao = new DateTime(2026, 11, 25, 0, 0, 0), TipoCategoria = TipoCategoriaEnum.Eletronico},
                new Produto() {Id = 4, Nome = "Camiseta Básica Algodão", Descricao = "Camiseta unissex 100% algodão, gola careca e corte tradicional", Preco = 49.90, Quantidade = 50, DataHora_Criacao = new DateTime(2026, 11, 25, 0, 0, 0), Ultima_Atualizacao = new DateTime(2026, 11, 25, 0, 0, 0), TipoCategoria = TipoCategoriaEnum.Roupa},
                new Produto() {Id = 5, Nome = "Sabonete Líquido Neutro 250ml", Descricao = "Sabonete líquido hidratante com pH balanceado para limpeza diária", Preco = 14.20, Quantidade = 40, DataHora_Criacao = new DateTime(2026, 11, 25, 0, 0, 0), Ultima_Atualizacao = new DateTime(2026, 11, 25, 0, 0, 0), TipoCategoria = TipoCategoriaEnum.Higiene},
                new Produto() {Id = 6, Nome = "Protetor Solar Facial FPS 50", Descricao = "Protetor solar toque seco com proteção UVA/UVB para todos os tipos de pele", Preco = 64.90, Quantidade = 20, DataHora_Criacao = new DateTime(2026, 11, 25, 0, 0, 0), Ultima_Atualizacao = new DateTime(2026, 11, 25, 0, 0, 0), TipoCategoria = TipoCategoriaEnum.Cosmetico}
            );
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<string>().HaveColumnType("varchar").HaveMaxLength(500);
        }
    }
}