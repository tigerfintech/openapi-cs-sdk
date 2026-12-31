using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using TigerOpenAPI.Common;
using TigerOpenAPI.Trade.Response;

namespace TigerOpenAPI.Tests.Unit
{
  /// <summary>Offline decoding through the SDK's response models and JSON settings.</summary>
  [TestFixture]
  public class ContractConditionalOrderFieldsTest
  {
    private static ContractItem ReadContract(string item, bool batch)
    {
      if (batch)
      {
        var response = JsonConvert.DeserializeObject<ContractsResponse>(
            "{\"code\":0,\"data\":{\"items\":[" + item + "]}}", TigerClient.JsonSet)!;
        Assert.That(response.Data["items"], Has.Count.EqualTo(1));
        return response.Data["items"][0];
      }
      return JsonConvert.DeserializeObject<ContractResponse>(
          "{\"code\":0,\"data\":" + item + "}", TigerClient.JsonSet)!.Data;
    }

    private static JObject SerializeContract(ContractItem contract)
    {
      return JObject.Parse(JsonConvert.SerializeObject(contract, TigerClient.JsonSet));
    }

    [Test]
    public void ContractFields_KeepExistingIdTypeAndNullableStringList()
    {
      var id = typeof(ContractItem).GetProperty(nameof(ContractItem.ContractId))!;
      Assert.That(id.PropertyType, Is.EqualTo(typeof(Int32)));
      Assert.That(id.GetCustomAttribute<JsonPropertyAttribute>()!.PropertyName, Is.EqualTo("contractId"));

      var supported = typeof(ContractItem).GetProperty(nameof(ContractItem.ConditionalOrderSupported))!;
      Assert.That(supported.PropertyType, Is.EqualTo(typeof(bool?)));
      var supportedJson = supported.GetCustomAttribute<JsonPropertyAttribute>()!;
      Assert.That(supportedJson.PropertyName, Is.EqualTo("conditionalOrderSupported"));
      Assert.That(supportedJson.NullValueHandling, Is.EqualTo(NullValueHandling.Ignore));

      var types = typeof(ContractItem).GetProperty(nameof(ContractItem.AvailableConditionalOrderTypes))!;
      Assert.That(types.PropertyType, Is.EqualTo(typeof(List<string>)));
      var typesJson = types.GetCustomAttribute<JsonPropertyAttribute>()!;
      Assert.That(typesJson.PropertyName, Is.EqualTo("availableConditionalOrderTypes"));
      Assert.That(typesJson.NullValueHandling, Is.EqualTo(NullValueHandling.Ignore));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void ContractFields_ReadTogetherAndKeepUnknownType(bool batch)
    {
      const string item = "{\"contractId\":2147483647,\"symbol\":\"AAPL\","
          + "\"conditionalOrderSupported\":true,"
          + "\"availableConditionalOrderTypes\":[\"MOO\",\"MOC\",\"FUTURE_ORDER_TYPE\"]}";
      var contract = ReadContract(item, batch);
      Assert.That(contract.ContractId, Is.EqualTo(Int32.MaxValue));
      Assert.That(contract.ConditionalOrderSupported, Is.EqualTo(true));
      Assert.That(contract.AvailableConditionalOrderTypes,
          Is.EqualTo(new[] { "MOO", "MOC", "FUTURE_ORDER_TYPE" }));
      var serialized = SerializeContract(contract);
      Assert.That(serialized["contractId"]!.Value<int>(), Is.EqualTo(Int32.MaxValue));
      Assert.That(serialized["conditionalOrderSupported"]!.Value<bool>(), Is.True);
      Assert.That(JToken.DeepEquals(serialized["availableConditionalOrderTypes"],
          JObject.Parse(item)["availableConditionalOrderTypes"]), Is.True);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void ContractFields_KeepFalseAndEmptyArray(bool batch)
    {
      const string item = "{\"contractId\":123,\"conditionalOrderSupported\":false,"
          + "\"availableConditionalOrderTypes\":[]}";
      var contract = ReadContract(item, batch);
      Assert.That(contract.ContractId, Is.EqualTo(123));
      Assert.That(contract.ConditionalOrderSupported.HasValue, Is.True);
      Assert.That(contract.ConditionalOrderSupported, Is.EqualTo(false));
      Assert.That(contract.AvailableConditionalOrderTypes, Is.Not.Null.And.Empty);
      var serialized = SerializeContract(contract);
      Assert.That(serialized["conditionalOrderSupported"], Is.Not.Null);
      Assert.That(serialized["conditionalOrderSupported"]!.Type, Is.EqualTo(JTokenType.Boolean));
      Assert.That(serialized["conditionalOrderSupported"]!.Value<bool>(), Is.False);
      Assert.That(serialized["availableConditionalOrderTypes"], Is.TypeOf<JArray>());
      Assert.That((JArray)serialized["availableConditionalOrderTypes"]!, Is.Empty);
    }

    [TestCase(false, "{\"contractId\":123}")]
    [TestCase(true, "{\"contractId\":123}")]
    [TestCase(false, "{\"contractId\":123,\"conditionalOrderSupported\":null,\"availableConditionalOrderTypes\":null}")]
    [TestCase(true, "{\"contractId\":123,\"conditionalOrderSupported\":null,\"availableConditionalOrderTypes\":null}")]
    public void ContractFields_MissingOrNullStayUnset(bool batch, string item)
    {
      var contract = ReadContract(item, batch);
      Assert.That(contract.ContractId, Is.EqualTo(123));
      Assert.That(contract.ConditionalOrderSupported, Is.Null);
      Assert.That(contract.AvailableConditionalOrderTypes, Is.Null);
      var serialized = SerializeContract(contract);
      Assert.That(serialized.ContainsKey("conditionalOrderSupported"), Is.False);
      Assert.That(serialized.ContainsKey("availableConditionalOrderTypes"), Is.False);
    }
  }
}
