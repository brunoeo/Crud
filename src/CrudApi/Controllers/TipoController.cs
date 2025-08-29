using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CrudApi.Data;
using CrudApi.Dtos;
using CrudApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudApi.Controllers
{
    [ApiController]
    [Route("api/tipo")]
    public class TipoController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public TipoController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddTipo(TipoDto tipoDto)
        {
            if (string.IsNullOrEmpty(tipoDto.Descricao)){
                return BadRequest("Descricao eh obrigatório.");
            }
            
            var tipo = new Tipo{
                Descricao = tipoDto.Descricao
            };

            _appDbContext.Tipo.Add(tipo);
            await _appDbContext.SaveChangesAsync();

            return Ok(new TipoDto{Id = tipo.Id, Descricao = tipo.Descricao});
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTipoById(int id)
        {
            var tipo = await _appDbContext.Tipo.FindAsync(id);

            if (tipo == null)
            {
                return NotFound(); // Retorna 404 se não encontrar
            }

            return Ok(new TipoDto{Id = tipo.Id, Descricao = tipo.Descricao});
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipo(int id)
        {
            var tipo = await _appDbContext.Tipo.FindAsync(id);

            if (tipo == null)
            {
                return NotFound(); // Retorna 404 se não encontrar
            }

            _appDbContext.Tipo.Remove(tipo);
            await _appDbContext.SaveChangesAsync();

            return Ok("Id: " + id + " deletado");

        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateTipo(int id, [FromBody] TipoDto updatedData)
        {
            var tipo = await _appDbContext.Tipo.FindAsync(id);

            if (tipo == null)
            {
                return NotFound(); // Retorna 404 se não encontrar
            }
            // Atualiza só os campos enviados (se não forem nulos)
            if (string.IsNullOrEmpty(updatedData.Descricao))
                tipo.Descricao = updatedData.Descricao;

            await _appDbContext.SaveChangesAsync();

            return Ok(new TipoDto{Id = tipo.Id, Descricao = tipo.Descricao});

        }
    }
}