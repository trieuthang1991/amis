using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace AMis.Lib.Models
{
    /// <summary>
    /// Request tạo yêu cầu sinh chứng từ
    /// </summary>
    public class SaveVoucherRequest
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; }

        [JsonProperty("branch_id")]
        public string BranchId { get; set; }

        [JsonProperty("data")]
        public VoucherData Data { get; set; }
    }

    /// <summary>
    /// Dữ liệu chứng từ
    /// </summary>
    public class VoucherData
    {
        [JsonProperty("ref_id")]
        public Guid? RefId { get; set; }

        [JsonProperty("ref_type")]
        public int RefType { get; set; }

        [JsonProperty("ref_no")]
        public string RefNo { get; set; }

        [JsonProperty("ref_date")]
        public DateTime RefDate { get; set; }

        [JsonProperty("posted_date")]
        public DateTime? PostedDate { get; set; }

        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("account_object_id")]
        public Guid? AccountObjectId { get; set; }

        [JsonProperty("account_object_name")]
        public string AccountObjectName { get; set; }

        [JsonProperty("account_object_address")]
        public string AccountObjectAddress { get; set; }

        [JsonProperty("contact_name")]
        public string ContactName { get; set; }

        [JsonProperty("journal_memo")]
        public string JournalMemo { get; set; }

        [JsonProperty("currency_id")]
        public string CurrencyId { get; set; }

        [JsonProperty("exchange_rate")]
        public decimal ExchangeRate { get; set; } = 1;

        [JsonProperty("ref_detail")]
        public List<VoucherDetail> RefDetail { get; set; } = new List<VoucherDetail>();
    }

    /// <summary>
    /// Chi tiết dòng chứng từ
    /// </summary>
    public class VoucherDetail
    {
        [JsonProperty("ref_detail_id")]
        public Guid? RefDetailId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("debit_account")]
        public string DebitAccount { get; set; }

        [JsonProperty("credit_account")]
        public string CreditAccount { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("amount_oc")]
        public decimal? AmountOC { get; set; }

        [JsonProperty("account_object_id")]
        public Guid? AccountObjectId { get; set; }

        [JsonProperty("sort_order")]
        public int SortOrder { get; set; }
    }
}
