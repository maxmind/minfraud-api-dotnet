using MaxMind.MinFraud.Util;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace MaxMind.MinFraud.Request
{
    /// <summary>
    /// Enumerated transaction report tags supported by the web service.
    /// </summary>
    public enum TransactionReportTag
    {
        /// <summary>
        /// The transaction was not fraudulent.
        /// </summary>
        [EnumMember(Value = "not_fraud")]
        NotFraud,

        /// <summary>
        /// You suspect the transaction is fraudulent but you have not
        /// received a chargeback.
        /// </summary>
        [EnumMember(Value = "suspected_fraud")]
        SuspectedFraud,

        /// <summary>
        /// The transaction is spam or abuse but you have not received a
        /// chargeback.
        /// </summary>
        [EnumMember(Value = "spam_or_abuse")]
        SpamOrAbuse,

        /// <summary>
        /// There was a chargeback on this transaction.
        /// </summary>
        [EnumMember(Value = "chargeback")]
        Chargeback,

        /// <summary>
        /// Clear a previous transaction report tag when new information
        /// indicates the initial classification was incorrect.
        /// </summary>
        [EnumMember(Value = "clear")]
        Clear,
    }

    /// <summary>
    /// The transaction information for a report you would like to file with
    /// MaxMind.
    /// </summary>
    public sealed record TransactionReport
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public TransactionReport() { }

        /// <summary>
        /// Constructor with validation.
        /// </summary>
        /// <param name="tag">The <c>TransactionReportTag</c> indicating the
        ///     type of report being made.</param>
        /// <param name="chargebackCode">A string which is provided by your
        ///     payment processor indicating <a href="https://en.wikipedia.org/wiki/Chargeback#Reason_codes">
        ///     the reason for the chargeback</a>.</param>
        /// <param name="ipAddress">Deprecated. The IP address reported to
        ///     MaxMind for the transaction. Use <c>transactionId</c>,
        ///     <c>minfraudId</c>, or <c>maxmindId</c> instead.</param>
        /// <param name="maxmindId">A unique eight character string identifying
        ///     a minFraud Standard or Premium request. These IDs are returned
        ///     in the <c>maxmindID</c> field of a response for a successful
        ///     minFraud request. This field is not required if you provide
        ///     the transaction's <c>minfraudId</c> or <c>transactionId</c>.
        ///     You are encouraged to provide it, if possible.</param>
        /// <param name="minfraudId">A UUID that identifies a minFraud Score,
        ///     minFraud Insights, or minFraud Factors request. This ID is
        ///     returned at <c>/id</c> in the response. This field is not
        ///     required if you provide the transaction's <c>maxmindId</c> or
        ///     <c>transactionId</c>. You are encouraged to provide it, if
        ///     possible.</param>
        /// <param name="notes">Your notes on the fraud tag associated with the
        ///     transaction. We manually review many reported transactions to
        ///     improve our scoring for you so any additional details to help
        ///     us understand context are helpful.</param>
        /// <param name="transactionId">The transaction ID you originally passed
        ///     to minFraud. This field is not required if you provide the
        ///     transaction's <c>maxmindId</c> or <c>minfraudId</c>. You are
        ///     encouraged to provide it, if possible.</param>
        [Obsolete("Use object initializer syntax.")]
        [SetsRequiredMembers]
        public TransactionReport(
            TransactionReportTag tag,
            string? chargebackCode = null,
            IPAddress? ipAddress = null,
            string? maxmindId = null,
            Guid? minfraudId = null,
            string? notes = null,
            string? transactionId = null
        )
        {
            if (ipAddress == null && (minfraudId == null || minfraudId == Guid.Empty)
                && string.IsNullOrEmpty(maxmindId) && string.IsNullOrEmpty(transactionId))
            {
                throw new ArgumentException(
                    "The user must pass at least one of the following: " +
                    "minfraudId, maxmindId, transactionId."
                );
            }

            IPAddress = ipAddress;
            Tag = tag;
            ChargebackCode = chargebackCode;
            MaxMindId = maxmindId;
            Notes = notes;
            TransactionId = transactionId;

            if (minfraudId != Guid.Empty)
            {
                MinFraudId = minfraudId;
            }
        }

        /// <summary>
        /// Constructor for backwards compatibility.
        /// </summary>
        [Obsolete]
        [SetsRequiredMembers]
        public TransactionReport(
            IPAddress? ipAddress,
            TransactionReportTag tagObsolete,
            string? chargebackCode = null,
            string? maxmindId = null,
            Guid? minfraudId = null,
            string? notes = null,
            string? transactionId = null
        ) : this(tagObsolete, chargebackCode, ipAddress, maxmindId, minfraudId, notes, transactionId)
        {
        }

        /// <summary>
        /// Deprecated. The IP address reported to MaxMind for the transaction.
        /// IP addresses are shared and change, so they do not identify a
        /// transaction reliably. Use <c>TransactionId</c>, <c>MinFraudId</c>,
        /// or <c>MaxMindId</c> instead. This property will be removed in 7.0.0.
        /// </summary>
        [Obsolete("Use TransactionId, MinFraudId, or MaxMindId to identify the transaction. This property will be removed in 7.0.0.")]
        [JsonPropertyName("ip_address")]
        [JsonConverter(typeof(IPAddressConverter))]
        public IPAddress? IPAddress { get; init; }

        /// <summary>
        /// The <c>TransactionReportTag</c> indicating the type of report
        /// being made.
        /// </summary>
        [JsonConverter(typeof(EnumMemberValueConverter<TransactionReportTag>))]
        [JsonPropertyName("tag")]
        public required TransactionReportTag Tag { get; init; }

        /// <summary>
        /// A string which is provided by your payment processor indicating
        /// <a href="https://en.wikipedia.org/wiki/Chargeback#Reason_codes">
        /// the reason for the chargeback</a>.
        /// </summary>
        [JsonPropertyName("chargeback_code")]
        public string? ChargebackCode { get; init; }

        /// <summary>
        /// A unique eight character string identifying a minFraud Standard or
        /// Premium request. These IDs are returned in the <c>maxmindID</c>
        /// field of a response for a successful minFraud request. A report
        /// needs at least one of <c>MaxMindId</c>, <c>MinFraudId</c>, or
        /// <c>TransactionId</c>. You are encouraged to provide it, if possible.
        /// </summary>
        [JsonPropertyName("maxmind_id")]
        public string? MaxMindId
        {
            get => field;
            init
            {
                if (value != null && value.Length != 8)
                {
                    throw new ArgumentException($"{nameof(value)} must be an eight character string.");
                }
                field = value;
            }
        }

        /// <summary>
        /// A UUID that identifies a minFraud Score, minFraud Insights, or
        /// minFraud Factors request. This ID is returned at <c>/id</c> in the
        /// response. A report needs at least one of <c>MaxMindId</c>,
        /// <c>MinFraudId</c>, or <c>TransactionId</c>. You are encouraged to
        /// provide it if the request was made to one of these services.
        /// </summary>
        [JsonPropertyName("minfraud_id")]
        public Guid? MinFraudId
        {
            get => field;
            init => field = value == Guid.Empty ? null : value;
        }

        /// <summary>
        /// Your notes on the fraud tag associated with the transaction. We
        /// manually review many reported transactions to improve our scoring
        /// for you so any additional details to help us understand context
        /// are helpful.
        /// </summary>
        [JsonPropertyName("notes")]
        public string? Notes { get; init; }

        /// <summary>
        /// The transaction ID you originally passed to minFraud. A report
        /// needs at least one of <c>MaxMindId</c>, <c>MinFraudId</c>, or
        /// <c>TransactionId</c>.
        /// </summary>
        [JsonPropertyName("transaction_id")]
        public string? TransactionId { get; init; }
    }
}