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
    [Route("api/evento")]
    public class EventoController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public EventoController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddEvento(EventoDto eventoDto)
        {
            if (string.IsNullOrEmpty(eventoDto.Nome) || eventoDto.TipoEventoId == null)
            {
                return BadRequest("Nome e TipoEventoId são obrigatórios.");
            }

            var tipo = await _appDbContext.Tipo.FindAsync(eventoDto.TipoEventoId);

            if (tipo == null)
            {
                return NotFound("Tipo nao encontrado");
            }

            var evento = new Evento
            {
                Nome = eventoDto.Nome,
                TipoId = (int)eventoDto.TipoEventoId
            };
            _appDbContext.Evento.Add(evento);
            await _appDbContext.SaveChangesAsync();

            return Ok(new EventoDto{Id = evento.Id, Nome = evento.Nome, TipoEventoId = evento.TipoId}); // Retorna 200 com o dto
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventoById(int id)
        {
            var evento = await _appDbContext.Evento.FindAsync(id);

            if (evento == null)
            {
                return NotFound(); // Retorna 404 se não encontrar
            }

            return Ok(new EventoDto{Id = evento.Id, Nome = evento.Nome, TipoEventoId = evento.TipoId}); // Retorna 200 com o dto
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvento(int id)
        {
            var evento = await _appDbContext.Evento.FindAsync(id);

            if (evento == null)
            {
                return NotFound(); // Retorna 404 se não encontrar
            }

            _appDbContext.Evento.Remove(evento);
            await _appDbContext.SaveChangesAsync();

            return Ok("Id: " + id + " deletado");

        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateEvento(int id, [FromBody] EventoDto updatedData)
        {
            var evento = await _appDbContext.Evento.FindAsync(id);
            Tipo tipo = null;
            if (evento == null)
            {
                return NotFound(); // Retorna 404 se não encontrar
            }
            // Atualiza só os campos enviados (se não forem nulos)
            if (!string.IsNullOrWhiteSpace(updatedData.Nome))
                evento.Nome = updatedData.Nome;

            if (updatedData.TipoEventoId != null)
                tipo = await _appDbContext.Tipo.FindAsync(updatedData.TipoEventoId);

            if (tipo == null)
                {
                    return NotFound("Tipo nao encontrado");
                }

                evento.TipoId = (int)updatedData.TipoEventoId;

            await _appDbContext.SaveChangesAsync();

            return Ok(new EventoDto{Id = evento.Id, Nome = evento.Nome, TipoEventoId = evento.TipoId}); // Retorna 200 com o dto

        }
    }
}