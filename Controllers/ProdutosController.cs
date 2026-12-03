using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Data;
using ProjetoFinal.Model;
using ProjetoFinal.Model.Enums;


namespace ProjetoFinal.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly DataContext _context;

        public ProdutosController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                List<Produto> produtos = await _context.TB_PRODUTOS.ToListAsync();
                return Ok(produtos);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpGet("Get/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                Produto p = await _context.TB_PRODUTOS.FirstOrDefaultAsync(pBusca => pBusca.Id == id);
                if (p == null)
                {
                    return NotFound("Produto não encontrado");
                }
                return Ok(p);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetNome/{nome}")]
        public async Task<IActionResult> GetNome(string nome)
        {
            try
            {
                List<Produto> lista = await _context.TB_PRODUTOS
                    .Where(p => p.Nome.ToLower().Contains(nome.ToLower()))
                    .ToListAsync();

                if (lista.Count == 0)
                {
                    return NotFound("Nenhum produto encontrado com esse nome.");
                }

                return Ok(lista);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetCategoria/{tipoCategoria}")]
        public async Task<IActionResult> GetCategoria(int tipoCategoria)
        {
            try
            {
                if (!Enum.IsDefined(typeof(TipoCategoriaEnum), tipoCategoria))
                {
                    return BadRequest("Essa categoria não existe");
                }

                TipoCategoriaEnum categoriaEnum = (TipoCategoriaEnum)tipoCategoria;

                List<Produto> filtrados = await _context.TB_PRODUTOS
                    .Where(p => p.TipoCategoria == categoriaEnum)
                    .ToListAsync();

                return Ok(filtrados);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        public async Task<IActionResult> Add(Produto novoProduto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(novoProduto.Nome))
                {
                    return BadRequest("Insira um nome para registrar o Produto");
                }
                if (novoProduto.Preco <= 0)
                {
                    return BadRequest("Insira um preço valido para registrar o Produto");
                }
                if (novoProduto.Quantidade <= 0)
                {
                    return BadRequest("Insira uma quantidade valida para registrar o Produto");
                }
                if (!Enum.IsDefined(novoProduto.TipoCategoria))
                {
                    return BadRequest("Insira uma categoria valida para registrar o Produto");
                }

                novoProduto.DataHora_Criacao = DateTime.Now;
                novoProduto.Ultima_Atualizacao = novoProduto.DataHora_Criacao;

                await _context.TB_PRODUTOS.AddAsync(novoProduto);
                await _context.SaveChangesAsync();

                return Ok(novoProduto.Id);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update(Produto novoProduto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(novoProduto.Nome))
                {
                    return BadRequest("Insira um nome para registrar o Produto");
                }
                if (novoProduto.Preco <= 0)
                {
                    return BadRequest("Insira um preço valido para registrar o Produto");
                }
                if (novoProduto.Quantidade <= 0)
                {
                    return BadRequest("Insira uma quantidade valida para registrar o Produto");
                }
                if (!Enum.IsDefined(novoProduto.TipoCategoria))
                {
                    return BadRequest("Insira uma categoria valida para registrar o Produto");
                }

                novoProduto.Ultima_Atualizacao = DateTime.Now;

                _context.TB_PRODUTOS.Update(novoProduto);
                int linhasAfetadas = await _context.SaveChangesAsync();

                return Ok(linhasAfetadas);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(int id)
        {
            try
            {
                Produto pRemover = await _context.TB_PRODUTOS.FirstOrDefaultAsync(p => p.Id == id);
                _context.TB_PRODUTOS.Remove(pRemover);

                int linhasAfetadas = await _context.SaveChangesAsync();

                return Ok(linhasAfetadas);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
