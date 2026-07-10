using System.ComponentModel;

namespace DailyMarketValueGenerator.Common
{
    /// <summary>
    /// Columns detail of trade csv. Must be as per csv sequence.
    /// </summary>
    public enum TradeCsvColumn
    {
        [Description("Trade Date")]
        TradeDate,
        [Description("Currency Amount")]
        CurrencyAmount,
        [Description("Price Value")]
        PriceValue,
        [Description("Units")]
        Units
    }

    /// <summary>
    /// Columns detail of trade csv. Must be as per csv sequence.
    /// </summary>
    public enum PriceCsvColumn
    {
        [Description("Price Date")]
        PriceDate,
        [Description("Price Value")]
        PriceValue,
    }

    /// <summary>
    /// Columns detail of trade csv. Must be as per csv sequence.
    /// </summary>
    public enum DailyMarketValueCsvColumn
    {
        [Description("Market Value Date")]
        MarketValueDate,
        [Description("Price Value")]
        PriceValue,
        [Description("Units")]
        Units,
        [Description("Market Value")]
        MarketValue
    }
}