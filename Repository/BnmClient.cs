using System.Globalization;
using System.Xml;
using Microsoft.VisualBasic;
using Superpower;


public class BnmClient
{
  private readonly HttpClient _client = new HttpClient();
  private async Task<XmlDocument?> GetRatesXml(DateOnly date)
  {

      using var request = new HttpRequestMessage(
          HttpMethod.Get,
          "https://www.bnm.md/ru/official_exchange_rates?get_xml=1&date=" + date.ToString("dd.MM.yyyy")
      );

      using var response = await _client.SendAsync(request);

      string result = await response.Content.ReadAsStringAsync();

      XmlDocument xDoc = new();
      xDoc.LoadXml(result);

      return xDoc;
  }

  public async Task<List<ExchangeRate>?> getRates(DateOnly date)
  {
    var xDoc = await GetRatesXml(date);
    if (xDoc == null)
      return null;

    var ExchangeRates  = ParseRates(xDoc, date);
    return ExchangeRates;
  }

  public List<ExchangeRate> ParseRates(XmlDocument xml, DateOnly date)
  {
    var ExchangeRates = new List<ExchangeRate>();
    var ratesXml = xml.DocumentElement;
    if (ratesXml == null)
      return ExchangeRates;
    foreach (XmlElement rate in xml)
    {
      var newRate = new ExchangeRate();

      var id = rate.Attributes.GetNamedItem("ID");
      foreach (XmlNode properties in rate)
      {
        if (properties.Name == "CharCode")
        {
          newRate.Code = properties.InnerText;
        }
        if (properties.Name == "Name")
        {
          newRate.Name = properties.InnerText;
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
}