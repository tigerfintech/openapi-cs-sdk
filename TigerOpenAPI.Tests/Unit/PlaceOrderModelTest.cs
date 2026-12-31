using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using TigerOpenAPI.Common;
using TigerOpenAPI.Common.Enum;
using TigerOpenAPI.Trade.Model;
using TigerOpenAPI.Trade.Response;
using TigerOpenAPI.Model;
using TigerOpenAPI.Tests.TestSupport;
using TigerOpenAPI.Trade;

namespace TigerOpenAPI.Tests.Unit
{
  /// <summary>
  /// Verifies PlaceOrderModel serialization: correct wire names, no leakage of null/default fields.
  /// </summary>
  [TestFixture]
  public class PlaceOrderModelTest
  {
    private static readonly JsonSerializerSettings Settings = TigerClient.JsonSet;

    private ContractItem _contract = null!;

    [SetUp]
    public void SetUp()
    {
      _contract = ContractItem.BuildStockContract("AAPL", Currency.USD.ToString());
    }

    [Test]
    public void IcebergOrder_SerializesDisplaySize_WithCorrectWireName()
    {
      var o = PlaceOrderModel.BuildIcebergOrder("ACC1", _contract, ActionType.BUY, 100, 150.0, 10);
      string json = JsonConvert.SerializeObject(o, Settings);

      Assert.That(json, Does.Contain("\"display_size\":"),
          "displaySize must use wire name 'display_size'");
      Assert.That(json, Does.Contain("\"order_type\":"),
          "orderType must use wire name 'order_type'");
      Assert.That(json, Does.Contain("ICEBERG"),
          "order_type value must be ICEBERG");
    }

    [Test]
    public void IcebergOrder_SimpleOverload_MinDisplaySizeDefaultsToDisplaySize()
    {
      // Gateway requires min_display_size; the simple overload defaults it to
      // displaySize so callers who don't care about it still get a valid order.
      var o = PlaceOrderModel.BuildIcebergOrder("ACC1", _contract, ActionType.BUY, 100, 150.0, 10);
      string json = JsonConvert.SerializeObject(o, Settings);

      Assert.That(json, Does.Contain("\"min_display_size\":10"),
          "min_display_size must default to displaySize on the simple overload");
    }

    [Test]
    public void IcebergOrder_NullOptional_NotPresentInJson()
    {
      // Full overload with explicit nulls — CheckIntervals/PriceType/StartTime/EndTime
      // stay optional and must be omitted (NullValueHandling.Ignore).
      var o = PlaceOrderModel.BuildIcebergOrder(
          "ACC1", _contract, ActionType.BUY, 100, 150.0,
          10, null, null, null, null, null);
      string json = JsonConvert.SerializeObject(o, Settings);

      Assert.That(json, Does.Not.Contain("min_display_size"),
          "min_display_size (null) must not appear in serialized JSON");
      Assert.That(json, Does.Not.Contain("check_intervals"),
          "check_intervals (null) must not appear in serialized JSON");
    }

    [Test]
    public void IcebergOrder_AllOptionalSet_AllPresentInJson()
    {
      long start = 1700000000000L;
      long end   = 1700000000000L + 4L * 3600 * 1000;
      var o = PlaceOrderModel.BuildIcebergOrder(
          "ACC1", _contract, ActionType.BUY, 100, 150.0,
          20, 5, 30, PlaceOrderModel.ICEBERG_PRICE_TYPE_LIMIT, start, end);
      string json = JsonConvert.SerializeObject(o, Settings);

      // All optional fields set — verify wire names present
      Assert.That(json, Does.Contain("display_size"));
      Assert.That(json, Does.Contain("min_display_size"));
      Assert.That(json, Does.Contain("check_intervals"),
          "CheckIntervals wire name must be 'check_intervals'");
    }

    [Test]
    public void IcebergOrder_SymbolAndAction_SerializedCorrectly()
    {
      var o = PlaceOrderModel.BuildIcebergOrder("ACC1", _contract, ActionType.SELL, 50, 200.0, 5);
      string json = JsonConvert.SerializeObject(o, Settings);

      Assert.That(json, Does.Contain("AAPL"),  "symbol value must be present");
      Assert.That(json, Does.Contain("SELL"),  "action value must be SELL");
    }

    private static JObject BuildWire(string method, ApiModel model)
    {
      var client = new TigerClient(TestClientFactory.CreateOfflineConfig());
      var request = new TigerRequest<PlaceOrderResponse> { ApiMethodName = method, ModelValue = model };
      client.BuildParams(request);
      var envelope = JObject.Parse(JsonConvert.SerializeObject(request, Settings));
      Assert.That((string?)envelope["method"], Is.EqualTo(method));
      Assert.That((string?)envelope["sign"], Is.Not.Empty);
      return JObject.Parse((string)envelope["biz_content"]!);
    }

    [TestCase(OrderType.MOO, TradeApiService.PLACE_ORDER)]
    [TestCase(OrderType.MOO, TradeApiService.PREVIEW_ORDER)]
    [TestCase(OrderType.MOC, TradeApiService.PLACE_ORDER)]
    [TestCase(OrderType.MOC, TradeApiService.PREVIEW_ORDER)]
    public void AuctionMarketFactory_BuildsFinalWire(OrderType type, string method)
    {
      var order = type == OrderType.MOO
          ? PlaceOrderModel.BuildMooOrder("ACC1", _contract, ActionType.BUY, 125, 2)
          : PlaceOrderModel.BuildMocOrder("ACC1", _contract, ActionType.BUY, 125, 2);
      var body = BuildWire(method, order);
      Assert.That((string?)body["order_type"], Is.EqualTo(type.ToString()));
      Assert.That((string?)body["time_in_force"], Is.EqualTo("DAY"));
      Assert.That((string?)body["trading_session_type"], Is.EqualTo("RTH"));
      Assert.That(body["outside_rth"]?.Type, Is.EqualTo(JTokenType.Boolean));
      Assert.That((bool?)body["outside_rth"], Is.False);
    }

    [TestCase(TradeApiService.PLACE_ORDER)]
    [TestCase(TradeApiService.PREVIEW_ORDER)]
    public void LimitOrderOutsideRthFalse_KeepsLegacyOmission(string method)
    {
      var order = PlaceOrderModel.BuildLimitOrder("ACC1", _contract, ActionType.BUY, 1, 100);
      order.OutsideRth = false;
      Assert.That(BuildWire(method, order)["outside_rth"], Is.Null);
    }

    private static List<OrderConditionModel> CreateConditions() => new()
    {
      new OrderConditionModel { Id = 1, Type = "PRICE", Value = "100.0000", Operator = "GE",
        Conjunction = "AND", ContractId = 9007199254740993L, TradingSessionType = "PRE_RTH_POST" },
      new OrderConditionModel { Id = 2, Type = "ASK_PRICE", Value = "99.0000", Operator = "LT",
        ContractId = long.MaxValue, TradingSessionType = "OVERNIGHT" },
      new OrderConditionModel { Id = 2, Type = "BID_PRICE", Value = "101.0000", Operator = "EQ",
        Conjunction = "OR", ContractId = 2147483648L, TradingSessionType = "HK_AUC_CTS" }
    };

    [TestCase(TradeApiService.PLACE_ORDER)]
    [TestCase(TradeApiService.MODIFY_ORDER)]
    public void Conditions_FullListAndSevenWireFields(string method)
    {
      ApiModel model;
      if (method == TradeApiService.MODIFY_ORDER)
        model = new ModifyOrderModel { Account = "ACC1", Id = 42, Conditions = CreateConditions() };
      else
      {
        var order = PlaceOrderModel.BuildMarketOrder("ACC1", _contract, ActionType.BUY, 10);
        order.Conditions = CreateConditions();
        order.TriggerCount = 3;
        model = order;
      }
      var body = BuildWire(method, model);
      var expected = JArray.Parse(@"[
        {""id"":1,""type"":""PRICE"",""value"":""100.0000"",""operator"":""GE"",""conjunction"":""AND"",""contract_id"":9007199254740993,""trading_session_type"":""PRE_RTH_POST""},
        {""id"":2,""type"":""ASK_PRICE"",""value"":""99.0000"",""operator"":""LT"",""contract_id"":9223372036854775807,""trading_session_type"":""OVERNIGHT""},
        {""id"":2,""type"":""BID_PRICE"",""value"":""101.0000"",""operator"":""EQ"",""conjunction"":""OR"",""contract_id"":2147483648,""trading_session_type"":""HK_AUC_CTS""}]");
      Assert.That(JToken.DeepEquals(body["conditions"], expected), Is.True, body.ToString());
      Assert.That(((JObject)body["conditions"]![1]!).Properties().Select(p => p.Name),
          Is.EqualTo(new[] { "id", "type", "value", "operator", "contract_id", "trading_session_type" }));
      Assert.That(body["conditions"]![0]!["value"]!.Type, Is.EqualTo(JTokenType.String));
      Assert.That(body.ToString(), Does.Not.Contain("contractInfo"));
      if (method == TradeApiService.MODIFY_ORDER)
      {
        Assert.That((long?)body["id"], Is.EqualTo(42));
        Assert.That(body["trigger_count"], Is.Null);
      }
      else
        Assert.That((int?)body["trigger_count"], Is.EqualTo(3));
    }

    [Test]
    public void MarketOrder_OmitsOcaOrders()
    {
      var order = PlaceOrderModel.BuildMarketOrder("ACC1", _contract, ActionType.BUY, 10);
      Assert.That(order.OcaOrders, Is.Null);
      Assert.That(JObject.Parse(JsonConvert.SerializeObject(order)).ContainsKey("oca_orders"), Is.False);
      Assert.That(BuildWire(TradeApiService.PLACE_ORDER, order).ContainsKey("oca_orders"), Is.False);
    }

    [Test]
    public void OcaMembers_SerializeIndependentConditions()
    {
      var order = PlaceOrderModel.BuildOCABracketsOrder(
          "ACC1", _contract, ActionType.BUY, 1,
          150.0, TimeInForce.DAY, false,
          90.0, TimeInForce.DAY, false, 89.0);
      var members = order.OcaOrders!;
      Assert.That(members, Has.Count.EqualTo(2));

      members[0].Conditions = new List<OrderConditionModel>
      {
        new OrderConditionModel { Id = 1, Type = "PRICE", Value = "999999.0000", Operator = "GT" }
      };
      members[0].TriggerCount = 1;

      var body = BuildWire(TradeApiService.PLACE_ORDER, order);
      Assert.That(body["conditions"], Is.Null);
      Assert.That(body["oca_orders"]![0]!["conditions"]![0]!["id"]!.Value<int>(), Is.EqualTo(1));
      Assert.That(body["oca_orders"]![0]!["trigger_count"]!.Value<int>(), Is.EqualTo(1));
      Assert.That(body["oca_orders"]![1]!["conditions"], Is.Null);
      Assert.That(body["oca_orders"]![1]!["trigger_count"], Is.Null);
    }

    [TestCase(null)]
    [TestCase(false)]
    public void Query_ConditionalFilterAndPageTokenSurviveFinalWire(bool? filter)
    {
      var model = new QueryOrderModel { Account = "ACC1", IsConditionalOrder = filter, PageToken = "page-2" };
      var body = BuildWire(TradeApiService.ORDERS, model);
      if (filter.HasValue)
      {
        Assert.That(body["is_conditional_order"]!.Type, Is.EqualTo(JTokenType.Boolean));
        Assert.That((bool?)body["is_conditional_order"], Is.EqualTo(filter));
      }
      else
        Assert.That(body["is_conditional_order"], Is.Null);
      Assert.That((string?)body["page_token"], Is.EqualTo("page-2"));
    }
  }
}
