using Newtonsoft.Json;

namespace TigerOpenAPI.Trade.Response
{
  /// <summary>Condition contract information as returned by the API; all fields retain their string values.</summary>
  public class ConditionContractInfo
  {
    [JsonProperty(PropertyName = "secType")]
    public string? SecType { get; set; }

    [JsonProperty(PropertyName = "symbol")]
    public string? Symbol { get; set; }

    [JsonProperty(PropertyName = "expiry")]
    public string? Expiry { get; set; }

    [JsonProperty(PropertyName = "strike")]
    public string? Strike { get; set; }

    [JsonProperty(PropertyName = "market")]
    public string? Market { get; set; }

    [JsonProperty(PropertyName = "right")]
    public string? Right { get; set; }

    [JsonProperty(PropertyName = "contractMajorDescription")]
    public string? ContractMajorDescription { get; set; }

    [JsonProperty(PropertyName = "contractExtraDescription")]
    public string? ContractExtraDescription { get; set; }
  }
}
