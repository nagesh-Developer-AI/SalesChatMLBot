using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class SalesRecord
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public string SellerP { get; set; }
    public string ItemS { get; set; }
    public string ItemTitle { get; set; }
    public string ItemDetails { get; set; }
    public float SellerPrice { get; set; }
    public int AvailableQuantity { get; set; }
    public float KickProductPrice { get; set; }
    public float MPPrecent { get; set; }
    public float MPExtraPrecent { get; set; }
    public float MinSellerPrice { get; set; }
    public float LiveSellerPrice { get; set; }
    public string CurrencyCode { get; set; }
    public float CompetitorPriceDiff { get; set; }
    public string Status { get; set; }
    public int LiveQuantity { get; set; }
    public string MarketPlaceName { get; set; }
    public int HandlingTime { get; set; }
    public string ItemCondition { get; set; }
}