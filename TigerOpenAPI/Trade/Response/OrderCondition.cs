using Newtonsoft.Json;

namespace TigerOpenAPI.Trade.Response
{
  public class OrderCondition
  {
    [JsonProperty(PropertyName = "id")]
    public long? Id { get; set; }

    [JsonProperty(PropertyName = "type")]
    public string? Type { get; set; }

    [JsonProperty(PropertyName = "value")]
    public string? Value { get; set; }

    [JsonProperty(PropertyName = "operator")]
    public string? Operator { get; set; }

    [JsonProperty(PropertyName = "conjunction")]
    public string? Conjunction { get; set; }

    [JsonProperty(PropertyName = "contractId")]
    public long? ContractId { get; set; }

    [JsonProperty(PropertyName = "tradingSessionType")]
    public string? TradingSessionType { get; set; }

    [JsonProperty(PropertyName = "contractInfo")]
    public ConditionContractInfo? ContractInfo { get; set; }
  }
}
