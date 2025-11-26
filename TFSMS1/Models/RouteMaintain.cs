using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TfactoryMng.Model;

public class RtList
{
    [Key]
    public int rId { get; set; }

    [Required, StringLength(100)]
    public string rName { get; set; } = string.Empty;

    [Required]
    public string StartLocationAddress { get; set; } = string.Empty;
    public double StartLocationLatitude { get; set; }
    public double StartLocationLongitude { get; set; }

    [Required]
    public string EndLocationAddress { get; set; } = string.Empty;
    public double EndLocationLatitude { get; set; }
    public double EndLocationLongitude { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public double Distance { get; set; }

    public int? CollectorId { get; set; }
    public Collector? Collector { get; set; }
    public ICollection<TripRecord> TripRecords { get; set; } = new List<TripRecord>();
}