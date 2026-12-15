using CryptoExchange.Net.Converters.SystemTextJson;
using System;
using System.Text.Json.Serialization;

namespace XT.Net.Objects.Models
{
    /// <summary>
    /// Open interest
    /// </summary>
    [SerializationModel]
    public record XTOpenInterest
    {
        /// <summary>
        /// ["<c>symbol</c>"] Symbol
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>openInterest</c>"] Open interest
        /// </summary>
        [JsonPropertyName("openInterest")]
        public decimal OpenInterest { get; set; }
        /// <summary>
        /// ["<c>openInterestUsd</c>"] Open interest usd
        /// </summary>
        [JsonPropertyName("openInterestUsd")]
        public decimal OpenInterestUsd { get; set; }
        /// <summary>
        /// ["<c>short_open_interest</c>"] Short open interest
        /// </summary>
        [JsonPropertyName("short_open_interest")]
        public decimal? ShortOpenInterest { get; set; }
        /// <summary>
        /// ["<c>short_open_interest_usd</c>"] Short open interest in USD
        /// </summary>
        [JsonPropertyName("short_open_interest_usd")]
        public decimal? ShortOpenInterestInUsd { get; set; }
        /// <summary>
        /// ["<c>long_open_interest</c>"] Long open interest
        /// </summary>
        [JsonPropertyName("long_open_interest")]
        public decimal? LongOpenInterest { get; set; }
        /// <summary>
        /// ["<c>long_open_interest_usd</c>"] Long open interest in USD
        /// </summary>
        [JsonPropertyName("long_open_interest_usd")]
        public decimal? LongOpenInterestInUsd { get; set; }
        /// <summary>
        /// ["<c>time</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("time")]
        public DateTime Timestamp { get; set; }
    }


}
