using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustakaGo.Data;
using PustakaGo.DTO;
using PustakaGo.Models;

namespace PustakaGo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DendaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DendaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Dendas
                .Select(x => new DendaResponse
                {
                    IdDenda = x.IdDenda,
                    IdPengembalian = x.IdPengembalian,
                    JenisDenda = x.JenisDenda,
                    Nominal = x.Nominal,
                    StatusBayar = x.StatusBayar,
                    TanggalBayar = x.TanggalBayar
                })
                .OrderByDescending(x => x.IdDenda)
                .ToListAsync();

            return Ok(data);
        }
        [HttpGet("user/{idUser}")]
        public async Task<IActionResult> GetByUser(int idUser)
        {
            var data = await (
                from d in _context.Dendas
                join pgb in _context.Pengembalians
                    on d.IdPengembalian equals pgb.IdPengembalian
                join pj in _context.Peminjamans
                    on pgb.IdPeminjaman equals pj.IdPeminjaman
                where pj.IdUser == idUser
                orderby d.IdDenda descending
                select new DendaResponse
                {
                    IdDenda = d.IdDenda,
                    IdPengembalian = d.IdPengembalian,
                    JenisDenda = d.JenisDenda,
                    Nominal = d.Nominal,
                    StatusBayar = d.StatusBayar,
                    TanggalBayar = d.TanggalBayar
                }
            ).ToListAsync();

            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.Dendas
                .Where(x => x.IdDenda == id)
                .Select(x => new DendaResponse
                {
                    IdDenda = x.IdDenda,
                    IdPengembalian = x.IdPengembalian,
                    JenisDenda = x.JenisDenda,
                    Nominal = x.Nominal,
                    StatusBayar = x.StatusBayar,
                    TanggalBayar = x.TanggalBayar
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return NotFound(new
                {
                    message = "Data denda tidak ditemukan."
                });

            return Ok(data);
        }

        [HttpGet("belum-lunas")]
        public async Task<IActionResult> BelumLunas()
        {
            var data = await _context.Dendas
                .Where(x => x.StatusBayar == "Belum Lunas")
                .Select(x => new DendaResponse
                {
                    IdDenda = x.IdDenda,
                    IdPengembalian = x.IdPengembalian,
                    JenisDenda = x.JenisDenda,
                    Nominal = x.Nominal,
                    StatusBayar = x.StatusBayar,
                    TanggalBayar = x.TanggalBayar
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpPut("bayar")]
        public async Task<IActionResult> Bayar(
            [FromBody] BayarDendaRequest request)
        {
            var denda = await _context.Dendas
                .FindAsync(request.IdDenda);

            if (denda == null)
                return NotFound(new
                {
                    message = "Data denda tidak ditemukan."
                });

            if (denda.StatusBayar == "Lunas")
                return BadRequest(new
                {
                    message = "Denda sudah dibayar."
                });

            denda.StatusBayar = "Lunas";
            denda.TanggalBayar = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Pembayaran denda berhasil."
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var denda = await _context.Dendas.FindAsync(id);

            if (denda == null)
                return NotFound(new
                {
                    message = "Data denda tidak ditemukan."
                });

            _context.Dendas.Remove(denda);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Data denda berhasil dihapus."
            });
        }
    }
}