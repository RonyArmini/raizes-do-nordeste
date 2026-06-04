using Microsoft.AspNetCore.Mvc;
using RaizesNordeste.Models;

namespace RaizesNordeste.Controllers
{
    public class PedidoController : Controller
    {
        // LISTA DE UNIDADES (mock)
        private static List<Unidade> unidades = new List<Unidade>
        {
            new Unidade { Id = 1, Nome = "Raízes do Nordeste - Serra", Cidade = "Serra" },
            new Unidade { Id = 2, Nome = "Raízes do Nordeste - Vitória", Cidade = "Vitória" },
            new Unidade { Id = 3, Nome = "Raízes do Nordeste - Vila Velha", Cidade = "Vila Velha" }
        };

        // LISTA DE PRODUTOS (mock)
        private static List<Produto> produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "X-Burger Nordestino", Categoria = "Lanches", Preco = 15.00m, Descricao = "Hambúrguer artesanal com molho especial.", UnidadeId = 1 },
            new Produto { Id = 2, Nome = "X-Bacon Raiz", Categoria = "Lanches", Preco = 18.00m, Descricao = "Hambúrguer com bacon crocante.", UnidadeId = 1 },
            new Produto { Id = 3, Nome = "Refrigerante Lata", Categoria = "Bebidas", Preco = 6.00m, Descricao = "Bebida gelada 350ml.", UnidadeId = 1 },

            new Produto { Id = 4, Nome = "X-Salada Nordeste", Categoria = "Lanches", Preco = 16.00m, Descricao = "Hambúrguer com salada fresca.", UnidadeId = 2 },
            new Produto { Id = 5, Nome = "Suco Natural", Categoria = "Bebidas", Preco = 7.00m, Descricao = "Suco natural da fruta.", UnidadeId = 2 },

            new Produto { Id = 6, Nome = "Combo Sertanejo", Categoria = "Combos", Preco = 25.00m, Descricao = "Lanche + batata + bebida.", UnidadeId = 3 },
            new Produto { Id = 7, Nome = "Sobremesa Doce de Leite", Categoria = "Sobremesas", Preco = 10.00m, Descricao = "Sobremesa cremosa.", UnidadeId = 3 }
        };

        // CARRINHO (simples em memória)
        private static List<CarrinhoItem> carrinho = new List<CarrinhoItem>();

        // =========================
        // TELA: SELEÇÃO DE UNIDADE
        // =========================
        public IActionResult Unidades()
        {
            return View(unidades);
        }

        // =========================
        // TELA: CARDÁPIO
        // =========================
        public IActionResult Cardapio(int unidadeId)
        {
            var produtosFiltrados = produtos.Where(p => p.UnidadeId == unidadeId).ToList();
            ViewBag.UnidadeId = unidadeId;
            return View(produtosFiltrados);
        }

        // =========================
        // AÇÃO: ADICIONAR AO CARRINHO
        // =========================
        public IActionResult AdicionarCarrinho(int id, int unidadeId)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto != null)
            {
                var itemExistente = carrinho.FirstOrDefault(c => c.ProdutoId == id);

                if (itemExistente != null)
                {
                    itemExistente.Quantidade++;
                }
                else
                {
                    carrinho.Add(new CarrinhoItem
                    {
                        ProdutoId = produto.Id,
                        NomeProduto = produto.Nome,
                        Preco = produto.Preco,
                        Quantidade = 1
                    });
                }

                TempData["MensagemSucesso"] = $"Produto \"{produto.Nome}\" adicionado ao carrinho com sucesso!";
            }

            return RedirectToAction("Cardapio", new { unidadeId = unidadeId });
        }

        // =========================
        // TELA: CARRINHO
        // =========================
        public IActionResult Carrinho()
        {
            return View(carrinho);
        }

        // =========================
        // DIMINUIR QUANTIDADE
        // =========================
        public IActionResult DiminuirQuantidade(int id)
        {
            var item = carrinho.FirstOrDefault(c => c.ProdutoId == id);

            if (item != null)
            {
                item.Quantidade--;

                if (item.Quantidade <= 0)
                {
                    carrinho.Remove(item);
                }
            }

            return RedirectToAction("Carrinho");
        }

        // =========================
        // AUMENTAR QUANTIDADE
        // =========================
        public IActionResult AumentarQuantidade(int id)
        {
            var item = carrinho.FirstOrDefault(c => c.ProdutoId == id);

            if (item != null)
            {
                item.Quantidade++;
            }

            return RedirectToAction("Carrinho");
        }

        // =========================
        // REMOVER ITEM
        // =========================
        public IActionResult RemoverItem(int id)
        {
            var item = carrinho.FirstOrDefault(c => c.ProdutoId == id);

            if (item != null)
            {
                carrinho.Remove(item);
            }

            return RedirectToAction("Carrinho");
        }

        // =========================
        // TELA: LOGIN
        // =========================
        public IActionResult Login()
        {
            return View();
        }

        // =========================
        // TELA: CADASTRO
        // =========================
        public IActionResult Cadastro()
        {
            return View();
        }

        // =========================
        // AÇÃO: CADASTRAR USUÁRIO
        // =========================
        [HttpPost]
        public IActionResult Cadastro(string nome, string email, string senha)
        {
            TempData["MensagemCadastro"] = "Cadastro realizado com sucesso! Agora faça seu login.";
            return RedirectToAction("Login");
        }

        // =========================
        // TELA: PAGAMENTO
        // =========================
        public IActionResult Pagamento()
        {
            return View(carrinho);
        }

        // =========================
        // TELA: CONFIRMAÇÃO
        // =========================
        public IActionResult Confirmacao()
        {
            return View();
        }

        // =========================
        // TELA: STATUS DO PEDIDO
        // =========================
        public IActionResult Status()
        {
            return View();
        }

        // =========================
        // TELA: PROMOÇÕES
        // =========================
        public IActionResult Promocoes()
        {
            return View();
        }

        // =========================
        // TELA: FIDELIDADE
        // =========================
        public IActionResult Fidelidade()
        {
            return View();
        }
    }
}