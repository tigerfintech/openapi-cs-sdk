using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using TigerOpenAPI.Common;
using TigerOpenAPI.Common.Enum;
using TigerOpenAPI.Model;
using TigerOpenAPI.Trade.Response;
using TigerOpenAPI.Trade.Model;

namespace TigerOpenAPI.Tests.Unit
{
  /// <summary>
  /// Tests for Trade Response classes — JSON deserialization and field mapping.
  /// Zero network — pure deserialization assertions.
  /// </summary>
  [TestFixture]
  public class TradeResponseTest
  {
    [Test]
    public void AccountsResponse_Deserialize()
    {
      string json = "{\"code\":0,\"message\":\"ok\",\"data\":{\"SEC\":[{\"account\":\"U123\",\"capability\":\"STK\",\"accountType\":\"GLOBAL\",\"status\":\"ACTIVE\"}]}}";
      var resp = JsonConvert.DeserializeObject<AccountsResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data.ContainsKey("SEC"), Is.True);
      Assert.That(resp.Data["SEC"][0].Account, Is.EqualTo("U123"));
      Assert.That(resp.Data["SEC"][0].Capability, Is.EqualTo("STK"));
      Assert.That(resp.Data["SEC"][0].AccountType, Is.EqualTo("GLOBAL"));
      Assert.That(resp.Data["SEC"][0].Status, Is.EqualTo("ACTIVE"));
    }

    [Test]
    public void PositionsResponse_Deserialize()
    {
      string json = "{\"code\":0,\"data\":{\"items\":[{\"account\":\"U123\",\"positionQty\":100,\"symbol\":\"AAPL\",\"secType\":\"STK\"}]}}";
      var resp = JsonConvert.DeserializeObject<PositionsResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data.Items.Count, Is.EqualTo(1));
      var pos = resp.Data.Items[0];
      Assert.That(pos.Account, Is.EqualTo("U123"));
      Assert.That(pos.PositionQty, Is.EqualTo(100.0));
      Assert.That(pos.Symbol, Is.EqualTo("AAPL"));
      Assert.That(pos.SecType, Is.EqualTo("STK"));
    }

    [Test]
    public void PositionDetail_ManyFields_Deserialize()
    {
      string json = @"{""account"":""U123"",""positionQty"":200,""salableQty"":100,
        ""averageCost"":150.5,""marketValue"":30000,""unrealizedPnl"":500,
        ""realizedPnl"":100,""unrealizedPnlPercent"":1.5,
        ""updateTimestamp"":1700000000,""symbol"":""AAPL"",""market"":""US"",
        ""secType"":""STK"",""currency"":""USD"",""multiplier"":1}";
      var detail = JsonConvert.DeserializeObject<PositionDetail>(json, TigerClient.JsonSet);
      Assert.That(detail.Account, Is.EqualTo("U123"));
      Assert.That(detail.PositionQty, Is.EqualTo(200.0));
      Assert.That(detail.SalableQty, Is.EqualTo(100.0));
      Assert.That(detail.AverageCost, Is.EqualTo(150.5));
      Assert.That(detail.MarketValue, Is.EqualTo(30000.0));
      Assert.That(detail.UnrealizedPnl, Is.EqualTo(500.0));
      Assert.That(detail.Symbol, Is.EqualTo("AAPL"));
      Assert.That(detail.Multiplier, Is.EqualTo(1.0));
    }

    [Test]
    public void PlaceOrderResponse_Deserialize()
    {
      string json = @"{""code"":0,""data"":{""id"":12345,""orders"":[{""id"":12345,""symbol"":""AAPL""}]}}";
      var resp = JsonConvert.DeserializeObject<PlaceOrderResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data.Id, Is.EqualTo(12345));
      Assert.That(resp.Data.Orders.Count, Is.EqualTo(1));
      Assert.That(resp.Data.Orders[0].Id, Is.EqualTo(12345));
    }

    [Test]
    public void SingleOrderResponse_Deserialize()
    {
      string json = @"{""code"":0,""data"":{""id"":99,""symbol"":""AAPL"",""orderType"":""LMT"",""limitPrice"":150.5,""status"":""Submitted""}}";
      var resp = JsonConvert.DeserializeObject<SingleOrderResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data.Id, Is.EqualTo(99));
      Assert.That(resp.Data.Symbol, Is.EqualTo("AAPL"));
      Assert.That(resp.Data.OrderType, Is.EqualTo("LMT"));
      Assert.That(resp.Data.LimitPrice, Is.EqualTo(150.5));
    }

    [Test]
    public void TradeOrder_FullDeserialize()
    {
      string json = @"{""id"":1,""orderId"":100,""symbol"":""AAPL"",""market"":""US"",
        ""secType"":""STK"",""currency"":""USD"",""action"":""BUY"",""orderType"":""LMT"",
        ""limitPrice"":150.0,""totalQuantity"":100,""filledQuantity"":0,
        ""status"":""Submitted"",""openTime"":1700000000,""latestTime"":1700000001,
        ""canModify"":true,""canCancel"":true,""isOpen"":true}";
      var order = JsonConvert.DeserializeObject<TradeOrder>(json, TigerClient.JsonSet);
      Assert.That(order.Id, Is.EqualTo(1));
      Assert.That(order.OrderId, Is.EqualTo(100));
      Assert.That(order.Symbol, Is.EqualTo("AAPL"));
      Assert.That(order.Market, Is.EqualTo("US"));
      Assert.That(order.Action, Is.EqualTo("BUY"));
      Assert.That(order.OrderType, Is.EqualTo("LMT"));
      Assert.That(order.LimitPrice, Is.EqualTo(150.0));
      Assert.That(order.TotalQuantity, Is.EqualTo(100));
      Assert.That(order.Status, Is.EqualTo(OrderStatus.Submitted));
      Assert.That(order.CanModify, Is.True);
      Assert.That(order.CanCancel, Is.True);
    }

    [Test]
    public void AccountsResponse_ErrorResponse()
    {
      string json = "{\"code\":40001,\"message\":\"invalid tiger id\"}";
      var resp = JsonConvert.DeserializeObject<AccountsResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.False);
      Assert.That(resp.Code, Is.EqualTo(40001));
      Assert.That(resp.Message, Is.EqualTo("invalid tiger id"));
    }

    [Test]
    public void PlaceOrderResponse_ErrorResponse()
    {
      string json = "{\"code\":1100,\"message\":\"trade response error\"}";
      var resp = JsonConvert.DeserializeObject<PlaceOrderResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.False);
      Assert.That(resp.Code, Is.EqualTo(1100));
    }

    private const string ConditionOrderJson = @"{""id"":42,""symbol"":""AAPL"",""secType"":""STK"",
      ""orderType"":""MOO"",""triggerStatus"":""PENDING"",""triggerCount"":2,""tradingSessionType"":""RTH"",
      ""conditions"":[
        {""id"":1,""type"":""PRICE"",""value"":""100.0000"",""operator"":""GE"",""conjunction"":""AND"",
          ""contractId"":9007199254740993,""tradingSessionType"":""PRE_RTH_POST"",
          ""contractInfo"":{""secType"":""OPT"",""symbol"":""MSFT"",""expiry"":""20261218"",""strike"":""100.0000"",
            ""market"":""US"",""right"":""CALL"",""contractMajorDescription"":""微软期权"",""contractExtraDescription"":""""}},
        {""id"":2,""type"":""ASK_PRICE"",""value"":""99.0000"",""operator"":""LT"",
          ""contractId"":9223372036854775807,""tradingSessionType"":""OVERNIGHT""},
        {""id"":2,""type"":""BID_PRICE"",""value"":""101.0000"",""operator"":""EQ"",""conjunction"":""OR"",
          ""contractId"":2147483648,""tradingSessionType"":""HK_AUC_CTS"",""contractInfo"":null}]}";

    private static void AssertConditionOrder(TradeOrder order)
    {
      var expected = JObject.Parse(ConditionOrderJson);
      var actual = JObject.Parse(JsonConvert.SerializeObject(order, TigerClient.JsonSet));
      // JsonSet omits null references, including both existing legs and new contractInfo.
      ((JObject)expected["conditions"]![2]!).Property("contractInfo")!.Remove();
      Assert.That(JToken.DeepEquals(actual["conditions"], expected["conditions"]), Is.True, actual.ToString());
      Assert.That(order.Symbol, Is.EqualTo("AAPL"));
      Assert.That(order.OrderType, Is.EqualTo("MOO"));
      Assert.That(order.TriggerStatus, Is.EqualTo("PENDING"));
      Assert.That(order.TriggerCount, Is.EqualTo(2));
      Assert.That(order.TradingSessionType, Is.EqualTo("RTH"));
      Assert.That(order.Conditions!.Select(c => c.Id), Is.EqualTo(new long?[] { 1, 2, 2 }));
      var first = order.Conditions[0];
      Assert.That(first.ContractId, Is.EqualTo(9007199254740993L));
      Assert.That(first.Value, Is.EqualTo("100.0000"));
      Assert.That(first.ContractInfo!.Symbol, Is.EqualTo("MSFT"));
      var info = (JObject)actual["conditions"]![0]!["contractInfo"]!;
      Assert.That(info.Count, Is.EqualTo(8));
      Assert.That(info.Properties().All(p => p.Value.Type == JTokenType.String), Is.True);
      Assert.That(first.ContractInfo.ContractExtraDescription, Is.EqualTo(string.Empty));
      Assert.That(order.Conditions[1].ContractInfo, Is.Null);
      Assert.That(order.Conditions[2].ContractInfo, Is.Null);
    }

    [Test]
    public void PlaceOrderResponse_ConditionsRetainAllContractInfoFields()
    {
      string json = "{\"code\":0,\"data\":{\"id\":42,\"orders\":[" + ConditionOrderJson + "]}}";
      var response = JsonConvert.DeserializeObject<PlaceOrderResponse>(json, TigerClient.JsonSet)!;
      Assert.That(response.IsSuccess(), Is.True);
      Assert.That(response.Data.Id, Is.EqualTo(42));
      Assert.That(response.Data.Orders, Has.Count.EqualTo(1));
      AssertConditionOrder(response.Data.Orders[0]);
    }

    [Test]
    public void OrderBatchResponse_ConditionsAndPageTokenRetainOriginalValues()
    {
      var response = JsonConvert.DeserializeObject<OrderBatchResponse>(
          "{\"code\":0,\"data\":{\"nextPageToken\":\"page-2\",\"items\":[" + ConditionOrderJson + "]}}",
          TigerClient.JsonSet)!;
      Assert.That(response.IsSuccess(), Is.True);
      Assert.That(response.Data.NextPageToken, Is.EqualTo("page-2"));
      AssertConditionOrder(response.Data.Items[0]);
    }

    [Test]
    public void QueryConditions_ExplicitlyCopiedToModifyRequestNeverSendContractInfo()
    {
      var order = JsonConvert.DeserializeObject<TradeOrder>(ConditionOrderJson, TigerClient.JsonSet)!;
      var model = new ModifyOrderModel { Account = "ACC1", Id = order.Id,
        Conditions = order.Conditions!.Select(c => new OrderConditionModel
        {
          Id = c.Id, Type = c.Type, Value = c.Value, Operator = c.Operator,
          Conjunction = c.Conjunction, ContractId = c.ContractId, TradingSessionType = c.TradingSessionType
        }).ToList() };
      var request = new TigerRequest<PlaceOrderResponse> { ApiMethodName = Trade.TradeApiService.MODIFY_ORDER, ModelValue = model };
      var client = new TigerClient(TestSupport.TestClientFactory.CreateOfflineConfig());
      client.BuildParams(request);
      var body = JObject.Parse(request.BizContent);
      var expected = (JArray)JObject.Parse(ConditionOrderJson)["conditions"]!;
      foreach (JObject condition in expected)
      {
        condition.Property("contractInfo")?.Remove();
        var contractId = condition["contractId"]!;
        condition.Property("contractId")!.Remove();
        condition.Add("contract_id", contractId);
        var session = condition["tradingSessionType"]!;
        condition.Property("tradingSessionType")!.Remove();
        condition.Add("trading_session_type", session);
      }
      Assert.That(JToken.DeepEquals(body["conditions"], expected), Is.True, request.BizContent);
      Assert.That(request.BizContent, Does.Not.Contain("contractInfo"));
      Assert.That(request.BizContent, Does.Not.Contain("contractMajorDescription"));
      Assert.That(body["trigger_count"], Is.Null);
    }
  }
}
