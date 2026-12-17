using System.Data.Common;
using System.Globalization;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using HtmlAgilityPack;
using Microsoft.VisualBasic;
using Npgsql;
using NpgsqlTypes;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;


public class BnmClient
{
  static private async Task<XmlDocument?> GetRatesXml(DateOnly date)
  {
    try
    {
      var client = new HttpClient();

      using var request = new HttpRequestMessage(
          HttpMethod.Get,
          "https://www.bnm.md/ru/official_exchange_rates?get_xml=1&date=" + date
      );

      using var response = await client.SendAsync(request);

      string result = await response.Content.ReadAsStringAsync();

      XmlDocument xDoc = new();
      xDoc.LoadXml(result);

      return xDoc;
    }
    catch (System.Exception)
    {
      return null;
    }
    
  }

  public static async Task<List<ExchangeRate>?> getRates(DateOnly date)
  {
    var xDoc = await GetRatesXml(date);
    if (xDoc == null)
      return null;

    var ExchangeRates = new List<ExchangeRate>{};

    var ratesXml = xDoc.DocumentElement;
    if (ratesXml == null) 
      return ExchangeRates;

    foreach (XmlElement rate in ratesXml)
    {
      var newRate = new ExchangeRate();

      var id = rate.Attributes.GetNamedItem("ID");
      foreach (XmlNode properties in rate)
      {
        if (properties.Name == "CharCode")
        {
          newRate.CurrencyCode = properties.InnerText;
        }
        if (properties.Name == "Name")
        {
          newRate.CurrencyName = properties.InnerText;
        }
        if (properties.Name == "Value")
        {
          newRate.Rate = decimal.Parse(properties.InnerText.Trim(), CultureInfo.InvariantCulture);
        }
        if (properties.Name == "Nominal")
        {
          newRate.Nominal = int.Parse(properties.InnerText.Trim(), CultureInfo.InvariantCulture);
        }
      }
      newRate.Date = date;
      ExchangeRates.Add(newRate);
    }
    return ExchangeRates;
  }

  
  public static async Task<List<Currency>?> GetCurrencies()
  {
    var toodayCources = await getRates(DateOnly.FromDateTime(DateTime.Now));

    var currencies = new List<Currency>();
    if (toodayCources == null) return null;

    foreach (var item in toodayCources)
    {
      currencies.Add(
        new Currency
        {
          Name = item.CurrencyName,
          Code = item.CurrencyCode
        }
      );
    }

    return currencies;
  }
}