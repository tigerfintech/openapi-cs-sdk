using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using TigerOpenAPI.Common.Enum;

namespace TigerOpenAPI.Trade.Model
{
  public class OrderTransactionsModel : TradeModel
  {
    // ’order_id‘ is the 'id' returned after placing an order
    [JsonProperty(PropertyName = "order_id")]
    public Int64 OrderId { get; set; }

    [JsonProperty(PropertyName = "sec_type"), Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
    public SecType SecType { get; set; }

    [JsonProperty(PropertyName = "symbol")]
    public string Symbol { get; set; }

    [JsonProperty(PropertyName = "right")]
    public string? Right { get; set; }

    [JsonProperty(PropertyName = "strike")]
    public string? Strike { get; set; }

    [JsonProperty(PropertyName = "expiry")]
    public string? Expiry { get; set; }

    /// <summary>Deprecated: will be removed in a future version. Use SinceDate instead.</summary>
    [JsonProperty(PropertyName = "start_date", NullValueHandling = NullValueHandling.Ignore), Obsolete("Use SinceDate instead")]
    public long? StartDate { get; set; }

    /// <summary>Deprecated: will be removed in a future version. Use ToDate instead.</summary>
    [JsonProperty(PropertyName = "end_date", NullValueHandling = NullValueHandling.Ignore), Obsolete("Use ToDate instead")]
    public long? EndDate { get; set; }

    /// <summary>Query start date, format yyyyMMdd.</summary>
    [JsonProperty(PropertyName = "since_date", NullValueHandling = NullValueHandling.Ignore)]
    public string? SinceDate { get; set; }

    /// <summary>Query end date, format yyyyMMdd.</summary>
    [JsonProperty(PropertyName = "to_date", NullValueHandling = NullValueHandling.Ignore)]
    public string? ToDate { get; set; }

    [JsonProperty(PropertyName = "limit")]
    public Int32 Limit { get; set; } = 20;

    public OrderTransactionsModel() : base()
    {
    }
  }
}

