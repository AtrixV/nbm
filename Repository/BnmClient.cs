using System.Data.Common;
using System.Globalization;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using HtmlAgilityPack;
using Microsoft.VisualBasic;
using Npgsql;
using NpgsqlTypes;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;


public class BnmClient
{
  static private async Task<string?> getRateSource(DateOnly endDate, int days = 0)
  {
    var client = new HttpClient();

    string body =
      "javax.faces.partial.ajax=true" +
      "&javax.faces.source=downloadReport" +
      "&javax.faces.partial.execute=%40all" +
      "&javax.faces.partial.render=input+iFrameContent+itemTree+iReportParams" +
      "&downloadReport=downloadReport" +
      "&f_content=f_content" +
      "&treeMenu_selection=0_5_4_0" +
      "&treeMenu_scrollState=0%2C0" +
      "&selectAllChkBox_input=on" +
      "&itemTree_selection=0%2C1%2C2%2C3%2C4%2C5%2C6%2C7%2C8%2C9%2C10%2C11%2C12%2C13%2C14%2C15%2C16%2C17%2C18%2C19%2C20%2C21%2C22%2C23%2C24%2C25%2C26%2C27%2C28%2C29%2C30%2C31%2C32%2C33%2C34%2C35%2C36%2C37%2C38%2C39%2C40%2C41%2C42%2C43%2C44%2C45%2C46%2C47%2C48%2C49%2C50%2C51%2C52%2C53%2C54%2C55%2C56%2C57%2C58%2C59%2C60%2C61%2C62%2C63%2C64%2C65%2C66%2C67%2C68%2C69%2C70%2C71%2C72%2C73%2C74%2C75%2C76%2C77%2C78%2C79%2C80" +
      "&itemTree_scrollState=0%2C0" +
      "&paramId=" +
      "&paramIdTest=%3Fid%3D0%26lang%3Dru" +
      "&agrType_focus=" +
      "&agrType_input=DOVRE7" +
      "&dateRep_input=" + DateOnly.FromDateTime(DateTime.Now).ToString() +
      "&dateRepBeg_input=" + endDate.AddDays(days * -1).ToString() +
      "&dateRepEnd_input=" + endDate.ToString() +
      "&report-tabview-comm_activeIndex=0" +
      "&javax.faces.ViewState=stateless";

    using var request = new HttpRequestMessage(
        HttpMethod.Post,
        "https://www.bnm.md/bdi/pages/reports/dovre/DOVRE7.xhtml"
    );

    request.Headers.Referrer = new Uri("https://www.bnm.md/bdi/pages/reports/dovre/DOVRE7.xhtml?id=0&lang=ru");

    request.Content = new StringContent(
        body,
        Encoding.UTF8,
        "application/x-www-form-urlencoded"
    );

    using var response = await client.SendAsync(request);

    string result = await response.Content.ReadAsStringAsync();

    var match = Regex.Match(
      result,
      @"<iframe[^>]*src=""([^""]+)"""
    );

    if (match.Success)
    {
      string reportPath = match.Groups[1].Value;
      return match.Groups[1].Value;
    }
    return null;
  }

  public static async Task<List<ExchangeRate>?> getRates(DateOnly endDate, int days = 0)
  {
    var client = new HttpClient();
    var rateSource = await getRateSource(endDate, days);
    if (string.IsNullOrEmpty(rateSource))
    {
      return null;
    }

    string reportUrl = new Uri(
          new Uri("https://www.bnm.md"),
          rateSource
      ).ToString();


    using var request = new HttpRequestMessage(
        HttpMethod.Get,
        reportUrl
    );
    request.Headers.Referrer = new Uri("https://www.bnm.md/bdi/pages/reports/dovre/DOVRE7.xhtml?id=0&lang=ru");

    using var response = await client.SendAsync(request);

    string result = await response.Content.ReadAsStringAsync();

    var document = new HtmlDocument();
    document.LoadHtml(result);

    var table = document.DocumentNode
        .SelectSingleNode("//table[@id='__bookmark_1']");

    var rows = table!.SelectNodes(".//tr");

    var names = new List<string>();
    foreach (var name in rows![1].SelectNodes("./th|./td")!.Skip(1))
    {
      names.Add(HtmlEntity.DeEntitize(name.InnerText).Trim());
    }

    var codes = new List<string>();
    foreach (var code in rows![3].SelectNodes("./th|./td")!.Skip(1))
    {
      codes.Add(HtmlEntity.DeEntitize(code.InnerText).Trim());
    }

    var nominals = new List<int>();
    foreach (var nominal in rows![4].SelectNodes("./th|./td")!.Skip(1))
    {
      nominals.Add(int.Parse(HtmlEntity.DeEntitize(nominal.InnerText).Trim()));
    }

    var ExchangeRates = new List<ExchangeRate>();

    foreach (var row in rows.Skip(6))
    {
      var cells = row.SelectNodes("./th|./td");

      for (int i = 1; i < cells!.Count; i++)
      {
        var cell = cells[i];
        var rate = decimal.Parse(
            cell.InnerText.Trim(),
            NumberStyles.Number,
            CultureInfo.InvariantCulture
        );
        var date = DateOnly.ParseExact(
            cells[0].InnerText.Trim(),
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture
        );
        ExchangeRates.Add(new ExchangeRate
        {
          CurrencyName = names[i - 1],
          CurrencyCode = codes[i - 1],
          Nominal = nominals[i - 1],
          Date = date,
          Rate = rate
        });
      }
    }
    return ExchangeRates.Count > 0 ? ExchangeRates : null;

  }
  public static async Task<List<Currency>?> GetCurrencies()
  {
    var toodayCources = await getRates(DateOnly.FromDateTime(DateTime.Now), 1);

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