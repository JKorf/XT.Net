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
        /// ["<c>shortOpenInterest</c>"] Short open interest
        /// </summary>
        [JsonPropertyName("shortOpenInterest")]
        public decimal? ShortOpenInterest { get; set; }
        /// <summary>
        /// ["<c>shortOpenInterestUsd</c>"] Short open interest in USD
        /// </summary>
        [JsonPropertyName("shortOpenInterestUsd")]
        public decimal? ShortOpenInterestInUsd { get; set; }
        /// <summary>
        /// ["<c>longOpenInterest</c>"] Long open interest
        /// </summary>
        [JsonPropertyName("longOpenInterest")]
        public decimal? LongOpenInterest { get; set; }
        /// <summary>
        /// ["<c>longOpenInterestUsd</c>"] Long open interest in USD
        /// </summary>
        [JsonPropertyName("longOpenInterestUsd")]
        public decimal? LongOpenInterestInUsd { get; set; }
        /// <summary>
        /// ["<c>time</c>"] Timestamp
        /// </summary>
        [JsonPropertyName("time")]
        public DateTime Timestamp { get; set; }
    }


}
