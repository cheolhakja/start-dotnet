namespace MyTest.Models;

public class Reservation
{
    public int Id { get; set; }

    // 서울시 '구' 이름(예: 강서, 양천, 마포, 용산 등)
    public string TheaterDistrict { get; set; } = string.Empty;
    public String MovieTitle { get; set; } = string.Empty;

    // 상영 시간
    public int StartHour { get; set; }   // 0~23
    public int StartMinute { get; set; } // 0~59
    public int EndHour { get; set; }     // 0~23
    public int EndMinute { get; set; }   // 0~59

    // 고객 정보
    public string Gender { get; set; } = string.Empty; // "male" 또는 "female"
    public int Age { get; set; } // 0 이상 가정

    // 좌석 (1~10)
    public int SeatRow { get; set; }    // 1~10
    public int SeatColumn { get; set; } // 1~10

    // 멤버십 할인
    public bool IsMembershipDiscount { get; set; }
}