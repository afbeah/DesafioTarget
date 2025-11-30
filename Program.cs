using System;
using System.Collections.Generic;
using System.Linq;

namespace Desafios
{
    public class Venda
    {
        public string Vendedor { get; set; }
        public decimal Valor { get; set; }
    }

    
    public class Produto
    {
        public int CodigoProduto { get; set; }
        public string DescricaoProduto { get; set; }
        public int Estoque { get; set; }
    }

    public class Movimentacao
    {
        public int Id { get; set; }
        
        public bool EhEntrada { get; set; } 
        
        public string Descricao { get; set; } 
        public int Quantidade { get; set; }
        public int CodigoProduto { get; set; }
    }

    public class Program
    {
        static decimal CalcularComissao(decimal valorVenda)
        {
            if (valorVenda < 100m)
            {
                return 0m;
            }
            
            else if (valorVenda < 500m)
            {
                return valorVenda * 0.01m;
            }
            
            else
            {
                return valorVenda * 0.05m;
            }
        }

        static int ProcessarMovimentacao(List<Produto> produtos, Movimentacao mov)
        {
            Produto produto = produtos.FirstOrDefault(p => p.CodigoProduto == mov.CodigoProduto);

            if (produto == null)
            {
                Console.WriteLine($"\n[ERRO] Produto com código {mov.CodigoProduto} não encontrado para movimentação {mov.Id}.");
                return -1; 
            }

            if (mov.EhEntrada)
            {
                produto.Estoque += mov.Quantidade;
            }
            else
            {
                if (produto.Estoque < mov.Quantidade)
                {
                    Console.WriteLine($"\n[AVISO] Tentativa de retirar {mov.Quantidade} de {produto.DescricaoProduto}. Estoque insuficiente ({produto.Estoque}). Movimentação não realizada.");
                    return produto.Estoque;
                }
                produto.Estoque -= mov.Quantidade;
            }

            Console.WriteLine($"\n[SUCESSO] Movimentação {mov.Id} ({mov.Descricao}) de {produto.DescricaoProduto} concluída.");
            return produto.Estoque;
        }

        static decimal CalcularJuros(decimal valor, DateTime vencimento)
        {
            DateTime hoje = DateTime.Today;
            
            int diasAtraso = (hoje - vencimento).Days;

            if (diasAtraso <= 0)
            {
                return 0m;
            }

            return valor * 0.025m * diasAtraso;
        }

        public static void Main(string[] args)
        {
            List<Venda> vendas = new List<Venda>
            {
                new Venda { Vendedor = "João Silva", Valor = 1200.50m }, new Venda { Vendedor = "João Silva", Valor = 950.75m },
                new Venda { Vendedor = "João Silva", Valor = 1800.00m }, new Venda { Vendedor = "João Silva", Valor = 1400.30m },
                new Venda { Vendedor = "João Silva", Valor = 1100.90m }, new Venda { Vendedor = "João Silva", Valor = 1550.00m },
                new Venda { Vendedor = "João Silva", Valor = 1700.80m }, new Venda { Vendedor = "João Silva", Valor = 250.30m },
                new Venda { Vendedor = "João Silva", Valor = 480.75m }, new Venda { Vendedor = "João Silva", Valor = 320.40m },

                new Venda { Vendedor = "Maria Souza", Valor = 2100.40m }, new Venda { Vendedor = "Maria Souza", Valor = 1350.60m },
                new Venda { Vendedor = "Maria Souza", Valor = 950.20m }, new Venda { Vendedor = "Maria Souza", Valor = 1600.75m },
                new Venda { Vendedor = "Maria Souza", Valor = 1750.00m }, new Venda { Vendedor = "Maria Souza", Valor = 1450.90m },
                new Venda { Vendedor = "Maria Souza", Valor = 400.50m }, new Venda { Vendedor = "Maria Souza", Valor = 180.20m },
                new Venda { Vendedor = "Maria Souza", Valor = 90.75m },

                new Venda { Vendedor = "Carlos Oliveira", Valor = 800.50m }, new Venda { Vendedor = "Carlos Oliveira", Valor = 1200.00m },
                new Venda { Vendedor = "Carlos Oliveira", Valor = 1950.30m }, new Venda { Vendedor = "Carlos Oliveira", Valor = 1750.80m },
                new Venda { Vendedor = "Carlos Oliveira", Valor = 1300.60m }, new Venda { Vendedor = "Carlos Oliveira", Valor = 300.40m },
                new Venda { Vendedor = "Carlos Oliveira", Valor = 500.00m }, new Venda { Vendedor = "Carlos Oliveira", Valor = 125.75m },

                new Venda { Vendedor = "Ana Lima", Valor = 1000.00m }, new Venda { Vendedor = "Ana Lima", Valor = 1100.50m },
                new Venda { Vendedor = "Ana Lima", Valor = 1250.75m }, new Venda { Vendedor = "Ana Lima", Valor = 1400.20m },
                new Venda { Vendedor = "Ana Lima", Valor = 1550.90m }, new Venda { Vendedor = "Ana Lima", Valor = 1650.00m },
                new Venda { Vendedor = "Ana Lima", Valor = 75.30m }, new Venda { Vendedor = "Ana Lima", Valor = 420.90m },
                new Venda { Vendedor = "Ana Lima", Valor = 315.40m },
            };

            List<Produto> produtos = new List<Produto>
            {
                new Produto { CodigoProduto = 101, DescricaoProduto = "Caneta Azul", Estoque = 150 },
                new Produto { CodigoProduto = 102, DescricaoProduto = "Caderno Universitário", Estoque = 75 },
                new Produto { CodigoProduto = 103, DescricaoProduto = "Borracha Branca", Estoque = 200 },
                new Produto { CodigoProduto = 104, DescricaoProduto = "Lápis Preto HB", Estoque = 320 },
                new Produto { CodigoProduto = 105, DescricaoProduto = "Marcador de Texto Amarelo", Estoque = 90 },
            };

            Console.WriteLine("=====================================================");
            Console.WriteLine("1. CÁLCULO DE COMISSÃO TOTAL POR VENDEDOR");
            Console.WriteLine("=====================================================");
            
            Dictionary<string, decimal> comissoesPorVendedor = new Dictionary<string, decimal>();

            foreach (Venda venda in vendas)
            {
                decimal comissao = CalcularComissao(venda.Valor);

                if (comissoesPorVendedor.ContainsKey(venda.Vendedor))
                {
                    comissoesPorVendedor[venda.Vendedor] += comissao;
                }
                else
                {
                    comissoesPorVendedor.Add(venda.Vendedor, comissao);
                }
            }

            foreach (var item in comissoesPorVendedor)
            {
                Console.WriteLine($"Vendedor: {item.Key,-20} | Total de Comissão: {item.Value:C2}");
            }

            Console.WriteLine("\n=====================================================");
            Console.WriteLine("2. LANÇAMENTO DE MOVIMENTAÇÃO DE ESTOQUE");
            Console.WriteLine("=====================================================");
            Console.WriteLine("--- Estoque Inicial ---");
            foreach (Produto p in produtos)
            {
                Console.WriteLine($"{p.CodigoProduto} - {p.DescricaoProduto,-25} | Estoque: {p.Estoque}");
            }

            Movimentacao mov1 = new Movimentacao
            {
                Id = 1,
                EhEntrada = false, 
                Descricao = "Venda para Cliente A",
                Quantidade = 20,
                CodigoProduto = 101
            };
            int estoqueFinal1 = ProcessarMovimentacao(produtos, mov1);
            Console.WriteLine($"-> Estoque Final do Produto 101: {estoqueFinal1}");

            Movimentacao mov2 = new Movimentacao
            {
                Id = 2,
                EhEntrada = true, 
                Descricao = "Recebimento do Fornecedor B",
                Quantidade = 50,
                CodigoProduto = 104
            };
            int estoqueFinal2 = ProcessarMovimentacao(produtos, mov2);
            Console.WriteLine($"-> Estoque Final do Produto 104: {estoqueFinal2}");

            Console.WriteLine("\n=====================================================");
            Console.WriteLine("3. CÁLCULO DE JUROS DE ATRASO (2.5% ao dia)");
            Console.WriteLine("=====================================================");

            decimal valor1 = 1500.00m;
            DateTime venc1 = DateTime.Today.AddDays(-5);
            decimal juros1 = CalcularJuros(valor1, venc1);
            Console.WriteLine($"Fatura 1 | Valor: {valor1:C2} | Vencimento: {venc1:dd/MM/yyyy}");
            Console.WriteLine($"   Juros (5 dias @ 2.5% ao dia): {juros1:C2} | Total a Pagar: {valor1 + juros1:C2}");

            decimal valor2 = 500.00m;
            DateTime venc2 = DateTime.Today.AddDays(10);
            decimal juros2 = CalcularJuros(valor2, venc2);
            Console.WriteLine($"Fatura 2 | Valor: {valor2:C2} | Vencimento: {venc2:dd/MM/yyyy}");
            Console.WriteLine($"   Juros (0 dias de atraso): {juros2:C2} | Total a Pagar: {valor2 + juros2:C2}");
        }
    }
}