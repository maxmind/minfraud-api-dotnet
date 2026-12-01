using System;
using System.Text.Json.Serialization;

namespace MaxMind.MinFraud.Response
{
    /// <summary>
    /// Information about the shipping address.
    /// </summary>
    public sealed record ShippingAddress : Address
    {
        /// <summary>
        /// Deprecated. This is <c>true</c> if the shipping address is
        /// associated with fraudulent transactions. The minFraud web service
        /// deprecated this field. This is <c>null</c> when the web service
        /// does not return it. It will be removed in 7.0.0.
        /// </summary>
        [Obsolete("The minFraud web service deprecated this field. It is null when the web service does not return it. It will be removed in 7.0.0.")]
        [JsonPropertyName("is_high_risk")]
        public bool? IsHighRisk { get; init; }

        /// <summary>
        /// The distance in kilometers from the shipping address to billing
        /// address.
        /// </summary>
        [JsonPropertyName("distance_to_billing_address")]
        public int? DistanceToBillingAddress { get; init; }
    }
}