using System.ComponentModel.DataAnnotations;

namespace ATTESTRH.Core.DTOs;

public class StatisticsRequestDto
{
    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    public StatisticsPeriod Period { get; set; } = StatisticsPeriod.Month;
}

public enum StatisticsPeriod
{
    Week = 1,
    TwoWeeks = 2,
    Month = 3,
    TwoMonths = 4,
    ThreeMonths = 5,
    SixMonths = 6,
    Year = 7
}

public class AccessStatisticsDto
{
    public int TotalAccess { get; set; }
    public int UniqueUsers { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public List<DailyAccessDto> DailyAccess { get; set; } = new();
}

public class DailyAccessDto
{
    public DateTime Date { get; set; }
    public int Count { get; set; }
}

public class AttestationStatisticsDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalGenerated { get; set; }
    public List<AttestationTypeStatDto> ByType { get; set; } = new();
    public List<DailyAttestationDto> DailyData { get; set; } = new();
}

public class AttestationTypeStatDto
{
    public string AttestationCode { get; set; } = string.Empty;
    public string AttestationNom { get; set; } = string.Empty;
    public int Count { get; set; }
    public bool IsGrouped { get; set; } // Pour ORIAS regroupé
}

public class DailyAttestationDto
{
    public DateTime Date { get; set; }
    public Dictionary<string, int> CountByType { get; set; } = new();
}

public class ExportStatisticsDto
{
    public byte[] FileContent { get; set; } = Array.Empty<byte>();
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
}
