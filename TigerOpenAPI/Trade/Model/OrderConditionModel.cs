using Newtonsoft.Json;

namespace TigerOpenAPI.Trade.Model
{
  /// <summary>Condition request fields. Response contract information is intentionally excluded.</summary>
  public class OrderConditionModel
  {
    /// <summary>Caller supplied group ID, independent of the condition contract ID.</summary>
    [JsonProperty(PropertyName = "id")]
    public long? Id { get; set; }

    /// <summary>PRICE, ASK_PRICE or BID_PRICE.</summary>
    [JsonProperty(PropertyName = "type")]
    public string? Type { get; set; }

    [JsonProperty(PropertyName = "value")]
    public string? Value { get; set; }

    /// <summary>EQ, NE, GT, LT, GE or LE.</summary>
    [JsonProperty(PropertyName = "operator")]
    public string? Operator { get; set; }

    [JsonProperty(PropertyName = "conjunction")]
    public string? Conjunction { get; set; }

    [JsonProperty(PropertyName = "contract_id")]
    public long? ContractId { get; set; }

    /// <summary>PRE_RTH_POST, OVERNIGHT, RTH, FULL, HK_AUC, HK_CTS or HK_AUC_CTS.</summary>
    [JsonProperty(PropertyName = "trading_session_type")]
    public string? TradingSessionType { get; set; }
  }
}
