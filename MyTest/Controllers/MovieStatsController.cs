using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyTest.Data;
using System.Data;

namespace MyTest.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase
{
    private readonly MovieDbContext _db;

    public StatisticsController(MovieDbContext db)
    {
        _db = db;
    }

    // ① 가장 많이 예매된 좌석의 행 Top 5
    [HttpGet("top-seats")]
    public async Task<IActionResult> GetTopSeats()
    {
        var result = await _db.Database
            .SqlQueryRaw<SeatCount>(
                @"SELECT TOP 5 SeatRow AS KeyValue, COUNT(*) AS Count
                  FROM Reservations
                  GROUP BY SeatRow
                  ORDER BY COUNT(*) DESC")
            .ToListAsync();

        return Ok(result);
    }

    // ② 영화별 가장 많이 예매된 좌석의 행 Top 5
    [HttpGet("movie-top-seats")]
    public async Task<IActionResult> GetMovieTopSeats()
    {
        var result = await _db.Database
            .SqlQueryRaw<MovieSeatCount>(
                @"SELECT TOP 5 MovieTitle, SeatRow, COUNT(*) AS Count
                  FROM Reservations
                  GROUP BY MovieTitle, SeatRow
                  ORDER BY COUNT(*) DESC")
            .ToListAsync();

        return Ok(result);
    }

    // ③ 남녀별 가장 많이 예매된 좌석의 행 Top 5
    [HttpGet("gender-top-seats")]
    public async Task<IActionResult> GetGenderTopSeats()
    {
        var result = await _db.Database
            .SqlQueryRaw<GenderSeatCount>(
                @"SELECT TOP 5 Gender, SeatRow, COUNT(*) AS Count
                  FROM Reservations
                  GROUP BY Gender, SeatRow
                  ORDER BY COUNT(*) DESC")
            .ToListAsync();

        return Ok(result);
    }

    // ④ 좌석별 세부 정보
    [HttpGet("seat-detail")]
    public async Task<IActionResult> GetSeatDetails()
    {
        var result = await _db.Database
            .SqlQueryRaw<SeatDetail>(
                @"SELECT SeatRow, SeatColumn, COUNT(*) AS Count
                  FROM Reservations
                  GROUP BY SeatRow, SeatColumn
                  ORDER BY SeatRow, SeatColumn")
            .ToListAsync();

        return Ok(result);
    }

    // ⑤ 영화별 예매 횟수
    [HttpGet("movie-count")]
    public async Task<IActionResult> GetMovieCounts()
    {
        var result = await _db.Database
            .SqlQueryRaw<KeyCount>(
                @"SELECT MovieTitle AS KeyValue, COUNT(*) AS Count
                  FROM Reservations
                  GROUP BY MovieTitle
                  ORDER BY COUNT(*) DESC")
            .ToListAsync();

        return Ok(result);
    }

    // ⑥ 남녀 예매 비율
    [HttpGet("gender-ratio")]
    public async Task<IActionResult> GetGenderRatio()
    {
        var result = await _db.Database
            .SqlQueryRaw<GenderRatio>(
                @"SELECT Gender, 
                         CAST(COUNT(*) * 100.0 / (SELECT COUNT(*) FROM Reservations) AS DECIMAL(5,2)) AS Ratio
                  FROM Reservations
                  GROUP BY Gender")
            .ToListAsync();

        return Ok(result);
    }

    // ⑦ 상영대별 (오전/오후) 예매 횟수
    [HttpGet("time-slot-count")]
    public async Task<IActionResult> GetTimeSlotCount()
    {
        var result = await _db.Database
            .SqlQueryRaw<KeyCount>(
                @"SELECT CASE WHEN StartHour < 12 THEN 'Morning' ELSE 'Afternoon' END AS KeyValue,
                         COUNT(*) AS Count
                  FROM Reservations
                  GROUP BY CASE WHEN StartHour < 12 THEN 'Morning' ELSE 'Afternoon' END")
            .ToListAsync();

        return Ok(result);
    }
}

// DTO 클래스들 (통계용)
public class KeyCount
{
    public string KeyValue { get; set; } = "";
    public int Count { get; set; }
}

public class SeatCount
{
    public int KeyValue { get; set; }
    public int Count { get; set; }
}

public class MovieSeatCount
{
    public string MovieTitle { get; set; } = "";
    public int SeatRow { get; set; }
    public int Count { get; set; }
}

public class GenderSeatCount
{
    public string Gender { get; set; } = "";
    public int SeatRow { get; set; }
    public int Count { get; set; }
}

public class SeatDetail
{
    public int SeatRow { get; set; }
    public int SeatColumn { get; set; }
    public int Count { get; set; }
}

public class GenderRatio
{
    public string Gender { get; set; } = "";
    public decimal Ratio { get; set; }
}

public class SeatCount
{
    public int KeyValue { get; set; }   // SeatRow 값
    public int Count { get; set; }      // 예약 수
}