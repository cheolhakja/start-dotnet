using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyTest.Data;
using MyTest.Models;

namespace MyTest.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationController : ControllerBase
{
    private readonly MovieDbContext _db;

    public ReservationController(MovieDbContext db) => _db = db;

    // 목록 조회
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.Reservations.AsNoTracking().ToListAsync());

    // 단건 조회
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
        => await _db.Reservations.FindAsync(id) is { } r ? Ok(r) : NotFound();

    // 등록
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Reservation r)
    {
        // ✅ 최소한의 서버 측 검증
        if (!(r.Gender is "male" or "female"))
            return BadRequest("gender must be 'male' or 'female'.");

        if (r.StartHour is < 0 or > 23 || r.EndHour is < 0 or > 23)
            return BadRequest("hour must be 0-23.");

        if (r.StartMinute is < 0 or > 59 || r.EndMinute is < 0 or > 59)
            return BadRequest("minute must be 0-59.");

        if (r.SeatRow is < 1 or > 10 || r.SeatColumn is < 1 or > 10)
            return BadRequest("seat row/column must be 1-10.");

        if (r.Age < 0)
            return BadRequest("age must be >= 0.");

        _db.Reservations.Add(r);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = r.Id }, r);
    }

    // 삭제
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _db.Reservations.FindAsync(id);
        if (r is null) return NotFound();

        _db.Reservations.Remove(r);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}