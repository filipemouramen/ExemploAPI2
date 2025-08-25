using Microsoft.AspNetCore.Mvc;
using ExemploAPI2.Models;

namespace ExemploAPI2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FreteController : Controller
    {
        [HttpPost("calcular-frete")]
        public IActionResult CalcularFrete([FromBody] Produto produto)
        {
            if (produto == null)
            {
                return BadRequest("Os dados são obrigatórios");
            }

            if (produto.Altura <= 0 || produto.Largura <= 0 || produto.Comprimento <= 0 || produto.Peso <= 0)
            {
                return BadRequest("As dimensões e o peso devem ser maiores do que zero");
            }

            double volume = produto.Altura * produto.Largura * produto.Comprimento;
            double taxaporcm3 = 0.01;

            double taxaEstado = produto.UF.ToUpper() switch
            {
                "SP" => 50.0,
                "RJ" => 60.0,
                "MG" => 55.0,
                _ => 70.0
            };

            double valorFrete = volume * taxaporcm3 + taxaEstado;

            return Ok(new { ValorFrete = valorFrete });
        }
    }
}