using System;
using Newtonsoft.Json;

namespace TigerOpenAPI.Quote.Response
{
  /// <summary>Optional US overnight trade snapshot; symbol and bid/ask remain on the outer quote.</summary>
  public class OvernightTrading
  {
    [JsonProperty(PropertyName = "latestPrice")]
    public Double? LatestPrice { get; set; }
    [JsonProperty(PropertyName = "preClose")]
    public Double? PreClose { get; set; }
    [JsonProperty(PropertyName = "volume")]
    public long? Volume { get; set; }
    [JsonProperty(PropertyName = "amount")]
    public Double? Amount { get; set; }
    [JsonProperty(PropertyName = "change")]
    public Double? Change { get; set; }
    [JsonProperty(PropertyName = "changeRate")]
    public Double? ChangeRate { get; set; }
    [JsonProperty(PropertyName = "amplitude")]
    public Double? Amplitude { get; set; }
    [JsonProperty(PropertyName = "timestamp")]
    public long? Timestamp { get; set; }
    [JsonProperty(PropertyName = "tradingStatus")]
    public int? TradingStatus { get; set; }
  }
}
