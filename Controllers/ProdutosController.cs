using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Data;
using ProjetoFinal.Model;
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


        



    }
}
