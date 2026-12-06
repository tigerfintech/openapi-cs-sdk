using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using NUnit.Framework;
using TigerOpenAPI.Common;
using TigerOpenAPI.Common.Enum;
using TigerOpenAPI.Quote.Model;
using TigerOpenAPI.Quote.Response;

namespace TigerOpenAPI.Tests.Unit
{
  /// <summary>
  /// Tests for Quote Response classes — JSON deserialization and field mapping.
  /// Zero network — pure deserialization assertions.
  /// </summary>
  [TestFixture]
  public class QuoteResponseTest
  {
    [Test]
    public void QuoteRealTimeQuoteResponse_Deserialize()
    {
      string json = @"{""code"":0,""data"":[{""symbol"":""AAPL"",""open"":190.0,""high"":195.0,
        ""low"":188.0,""close"":192.5,""preClose"":189.0,""latestPrice"":192.5,
        ""askPrice"":192.6,""askSize"":100,""bidPrice"":192.4,""bidSize"":200,
        ""volume"":1000000,""amount"":123456.78,""latestTime"":1700000000,""status"":""NORMAL""}]}";
      var resp = JsonConvert.DeserializeObject<QuoteRealTimeQuoteResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data.Count, Is.EqualTo(1));
      var item = resp.Data[0];
      Assert.That(item.Symbol, Is.EqualTo("AAPL"));
      Assert.That(item.Open, Is.EqualTo(190.0));
      Assert.That(item.High, Is.EqualTo(195.0));
      Assert.That(item.Low, Is.EqualTo(188.0));
      Assert.That(item.Close, Is.EqualTo(192.5));
      Assert.That(item.PreClose, Is.EqualTo(189.0));
      Assert.That(item.LatestPrice, Is.EqualTo(192.5));
      Assert.That(item.AskPrice, Is.EqualTo(192.6));
      Assert.That(item.AskSize, Is.EqualTo(100));
      Assert.That(item.BidPrice, Is.EqualTo(192.4));
      Assert.That(item.BidSize, Is.EqualTo(200));
      Assert.That(item.Volume, Is.EqualTo(1000000));
      Assert.That(item.Amount, Is.EqualTo(123456.78));
      Assert.That(item.Status, Is.EqualTo(StockStatus.NORMAL));
      Assert.That(item.OvernightTrading, Is.Null);
    }

    [Test]
    public void QuoteRealTimeQuote_OptionalOvernightWireAndSnapshot()
    {
      var model = new QuoteSymbolModel { Symbols = new List<string> { "AAPL" } };
      var omitted = JsonConvert.SerializeObject(model, TigerClient.JsonSet);
      Assert.That(omitted, Does.Not.Contain("include_overnight"));
      model.IncludeOvernight = false;
      Assert.That(JsonConvert.SerializeObject(model, TigerClient.JsonSet), Does.Contain("\"include_overnight\":false"));
      model.IncludeOvernight = true;
      Assert.That(JsonConvert.SerializeObject(model, TigerClient.JsonSet), Does.Contain("\"include_overnight\":true"));

      const string json = "{\"code\":0,\"data\":[{\"symbol\":\"AAPL\",\"bidPrice\":150," +
          "\"overnightTrading\":{\"latestPrice\":152.5,\"volume\":0,\"tradingStatus\":5}}]}";
      var response = JsonConvert.DeserializeObject<QuoteRealTimeQuoteResponse>(json, TigerClient.JsonSet)!;
      var item = response.Data[0];
      Assert.That(item.OvernightTrading, Is.Not.Null);
      var overnight = item.OvernightTrading!;
      Assert.That(overnight.LatestPrice, Is.EqualTo(152.5));
      Assert.That(overnight.Volume, Is.EqualTo(0));
      Assert.That(overnight.TradingStatus, Is.EqualTo(5));
      Assert.That(item.BidPrice, Is.EqualTo(150));
    }

    [Test]
    public void QuoteRealTimeQuoteResponse_DeserializeCryptoAmount()
    {
      string json = @"{""code"":0,""data"":[{""symbol"":""BTCUSD"",""latestPrice"":65000.0,
        ""volume"":0,""amount"":987654.32}]}";
      var resp = JsonConvert.DeserializeObject<QuoteRealTimeQuoteResponse>(json, TigerClient.JsonSet);

      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data.Count, Is.EqualTo(1));
      Assert.That(resp.Data[0].Symbol, Is.EqualTo("BTCUSD"));
      Assert.That(resp.Data[0].Amount, Is.EqualTo(987654.32));
    }

    [Test]
    public void QuoteKlineResponse_Deserialize()
    {
      string json = @"{""code"":0,""data"":[{""symbol"":""AAPL"",""period"":""day"",
        ""items"":[{""open"":190,""high"":195,""low"":188,""close"":192,""volume"":1000,
        ""volumeDecimal"":1000.125,""time"":1700000000},{""open"":192,""high"":196,""low"":191,
        ""close"":195,""volume"":500,""time"":1700000060}]}]}";
      var resp = JsonConvert.DeserializeObject<QuoteKlineResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data.Count, Is.EqualTo(1));
      var item = resp.Data[0];
      Assert.That(item.Symbol, Is.EqualTo("AAPL"));
      Assert.That(item.Period, Is.EqualTo("day"));
      Assert.That(item.Items.Count, Is.EqualTo(2));
      var point = item.Items[0];
      Assert.That(point.Open, Is.EqualTo(190.0));
      Assert.That(point.High, Is.EqualTo(195.0));
      Assert.That(point.Low, Is.EqualTo(188.0));
      Assert.That(point.Close, Is.EqualTo(192.0));
      Assert.That(point.Volume, Is.EqualTo(1000));
      Assert.That(point.VolumeDecimal, Is.EqualTo(1000.125));
      Assert.That(item.Items[1].VolumeDecimal, Is.Null);
    }

    [Test]
    public void QuoteTimelineResponse_Deserialize()
    {
      string json = @"{""code"":0,""data"":[{""symbol"":""BTC.USD"",""period"":""1m"",
        ""preClose"":190.0,""intraday"":{""items"":[{""price"":191.0,""avgPrice"":190.5,
        ""volume"":10,""volumeDecimal"":10.75,""time"":1700000000},{""price"":192.0,
        ""avgPrice"":191.0,""volume"":11,""time"":1700000060}]}}]}";
      var resp = JsonConvert.DeserializeObject<QuoteTimelineResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data[0].Symbol, Is.EqualTo("BTC.USD"));
      Assert.That(resp.Data[0].Period, Is.EqualTo("1m"));
      Assert.That(resp.Data[0].PreClose, Is.EqualTo(190.0));
      Assert.That(resp.Data[0].Intraday.Items[0].VolumeDecimal, Is.EqualTo(10.75));
      Assert.That(resp.Data[0].Intraday.Items[1].VolumeDecimal, Is.Null);
    }

    [Test]
    public void QuotePermissionResponse_Deserialize()
    {
      string json = @"{""code"":0,""data"":[{""name"":""STK"",""expireAt"":1700000000}]}";
      var resp = JsonConvert.DeserializeObject<QuotePermissionResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data.Count, Is.EqualTo(1));
      Assert.That(resp.Data[0].Name, Is.EqualTo("STK"));
      Assert.That(resp.Data[0].ExpireAt, Is.EqualTo(1700000000));
    }

    [Test]
    public void UserTokenResponse_Deserialize()
    {
      string json = @"{""code"":0,""data"":{""token"":""abc123"",""expire_at"":1700000000}}";
      var resp = JsonConvert.DeserializeObject<UserTokenResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data.Token, Is.EqualTo("abc123"));
    }

    [Test]
    public void QuoteRealTimeQuoteResponse_ErrorResponse()
    {
      string json = "{\"code\":2100,\"message\":\"stock response error\"}";
      var resp = JsonConvert.DeserializeObject<QuoteRealTimeQuoteResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.False);
      Assert.That(resp.Code, Is.EqualTo(2100));
    }

    [Test]
    public void QuoteDelayResponse_Deserialize()
    {
      string json = @"{""code"":0,""data"":[{""symbol"":""AAPL"",""delay"":0}]}";
      var resp = JsonConvert.DeserializeObject<QuoteDelayResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data[0].Symbol, Is.EqualTo("AAPL"));
      Assert.That(resp.Data[0].Delay, Is.EqualTo(0));
    }

    [Test]
    public void QuoteOvernightResponse_Deserialize()
    {
      string json = @"{""code"":0,""data"":[{""symbol"":""AAPL"",""latestPrice"":224.5,
        ""askPrice"":224.6,""askSize"":12,""bidPrice"":224.4,""bidSize"":8,
        ""preClose"":220.0,""volume"":1000,""amount"":224500.0,""change"":4.5,
        ""changeRate"":0.02045,""amplitude"":0.03,""timestamp"":1720000000000,
        ""tradingStatus"":5}]}";
      var resp = JsonConvert.DeserializeObject<QuoteOvernightResponse>(json, TigerClient.JsonSet);
      Assert.That(resp.IsSuccess(), Is.True);
      Assert.That(resp.Data, Has.Count.EqualTo(1));
      var item = resp.Data[0];
      Assert.That(item.Symbol, Is.EqualTo("AAPL"));
      Assert.That(item.LatestPrice, Is.EqualTo(224.5));
      Assert.That(item.AskPrice, Is.EqualTo(224.6));
      Assert.That(item.AskSize, Is.EqualTo(12));
      Assert.That(item.BidPrice, Is.EqualTo(224.4));
      Assert.That(item.BidSize, Is.EqualTo(8));
      Assert.That(item.PreClose, Is.EqualTo(220.0));
      Assert.That(item.Volume, Is.EqualTo(1000));
      Assert.That(item.Amount, Is.EqualTo(224500.0));
      Assert.That(item.Change, Is.EqualTo(4.5));
      Assert.That(item.ChangeRate, Is.EqualTo(0.02045));
      Assert.That(item.Amplitude, Is.EqualTo(0.03));
      Assert.That(item.Timestamp, Is.EqualTo(1720000000000L));
      Assert.That(item.TradingStatus, Is.EqualTo(5));
    }
  }
}
