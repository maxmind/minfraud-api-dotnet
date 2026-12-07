using MaxMind.MinFraud.Request;
using System;
using System.Net;
using Xunit;

namespace MaxMind.MinFraud.UnitTest.Request
{
    public class TransactionReportTest
    {
        [Fact]
        public void TestAll()
        {
            var chargebackCode = "4853";
            var maxmindId = "abcd1234";
            var minfraudId = Guid.NewGuid();
            var notes = "This was an account takeover.";
            var transactionId = "txn123";

            var report = new TransactionReport
            {
                Tag = TransactionReportTag.Chargeback,
                ChargebackCode = chargebackCode,
                MaxMindId = maxmindId,
                MinFraudId = minfraudId,
                Notes = notes,
                TransactionId = transactionId
            };

            Assert.Equal(TransactionReportTag.Chargeback, report.Tag);
            Assert.Equal(maxmindId, report.MaxMindId);
            Assert.Equal(minfraudId, report.MinFraudId);
            Assert.Equal(notes, report.Notes);
            Assert.Equal(transactionId, report.TransactionId);
        }

        [Fact]
        public void TestGuidEmptyIsNormalized()
        {
            var report = new TransactionReport
            {
                Tag = TransactionReportTag.NotFraud,
                MinFraudId = Guid.Empty
            };
            Assert.Null(report.MinFraudId);
        }

        [Fact]
        public void TestConstructorValidation()
        {
#pragma warning disable CS0618 // Type or member is obsolete
            // Constructor requires at least one identifier
            Assert.Throws<ArgumentException>(() =>
                new TransactionReport(tag: TransactionReportTag.NotFraud));

            // Constructor with valid identifier succeeds
            var report = new TransactionReport(
                tag: TransactionReportTag.Chargeback,
                transactionId: "txn123");
            Assert.Equal(TransactionReportTag.Chargeback, report.Tag);
            Assert.Equal("txn123", report.TransactionId);

            // Constructor normalizes Guid.Empty to null
            report = new TransactionReport(
                tag: TransactionReportTag.NotFraud,
                minfraudId: Guid.Empty,
                transactionId: "txn123");
            Assert.Null(report.MinFraudId);

            // The deprecated IP address still counts as an identifier
            report = new TransactionReport(
                tag: TransactionReportTag.Chargeback,
                ipAddress: IPAddress.Parse("1.1.1.1"));
            Assert.Equal(IPAddress.Parse("1.1.1.1"), report.IPAddress);
#pragma warning restore CS0618
        }

        [Theory]
        [InlineData("abcd123")]
        [InlineData("")]
        [InlineData("abcd12345")]
        public void TestMaxMindIdIsInvalid(string? maxmindId)
        {
            Assert.Throws<ArgumentException>(() => new TransactionReport
            {
                Tag = TransactionReportTag.SpamOrAbuse,
                MaxMindId = maxmindId
            });
        }

        [Fact]
        public void TestClearTag()
        {
            var report = new TransactionReport
            {
                Tag = TransactionReportTag.Clear,
                TransactionId = "txn123"
            };
            Assert.Equal(TransactionReportTag.Clear, report.Tag);
        }
    }
}
