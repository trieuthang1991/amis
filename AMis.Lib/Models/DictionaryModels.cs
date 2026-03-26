using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace AMis.Lib.Models
{
    /// <summary>
    /// Loại danh mục (data_type)
    /// </summary>
    public enum DictionaryType
    {
        /// <summary>Đối tượng (khách hàng, nhà cung cấp, nhân viên)</summary>
        AccountObject = 1,
        /// <summary>Đơn vị tổ chức</summary>
        OrganizationUnit = 6
    }

    /// <summary>
    /// Request lấy danh mục
    /// </summary>
    public class GetDictionaryRequest
    {
        [JsonProperty("data_type")]
        public int DataType { get; set; }

        [JsonProperty("skip")]
        public int Skip { get; set; }

        [JsonProperty("take")]
        public int Take { get; set; } = 100;

        [JsonProperty("app_id")]
        public string AppId { get; set; }

        [JsonProperty("last_sync_time")]
        public string LastSyncTime { get; set; }
    }

    /// <summary>
    /// Request lưu danh mục
    /// </summary>
    public class SaveDictionaryRequest
    {
        [JsonProperty("data_type")]
        public int DataType { get; set; }

        [JsonProperty("app_id")]
        public string AppId { get; set; }

        [JsonProperty("data")]
        public List<AccountObject> Data { get; set; } = new List<AccountObject>();
    }

    /// <summary>
    /// Đối tượng kế toán (khách hàng / nhà cung cấp / nhân viên)
    /// </summary>
    public class AccountObject
    {
        [JsonProperty("account_object_id")]
        public Guid? AccountObjectId { get; set; }

        [JsonProperty("account_object_code")]
        public string AccountObjectCode { get; set; }

        [JsonProperty("account_object_name")]
        public string AccountObjectName { get; set; }

        /// <summary>0 = Tổ chức, 1 = Cá nhân</summary>
        [JsonProperty("account_object_type")]
        public int AccountObjectType { get; set; }

        /// <summary>0 = Nữ, 1 = Nam</summary>
        [JsonProperty("gender")]
        public int? Gender { get; set; }

        [JsonProperty("is_vendor")]
        public bool IsVendor { get; set; }

        [JsonProperty("is_customer")]
        public bool IsCustomer { get; set; }

        [JsonProperty("is_employee")]
        public bool IsEmployee { get; set; }

        [JsonProperty("organization_unit_id")]
        public Guid? OrganizationUnitId { get; set; }

        [JsonProperty("inactive")]
        public bool Inactive { get; set; }

        [JsonProperty("agreement_salary")]
        public decimal? AgreementSalary { get; set; }

        [JsonProperty("salary_coefficient")]
        public decimal? SalaryCoefficient { get; set; }

        [JsonProperty("insurance_salary")]
        public decimal? InsuranceSalary { get; set; }

        [JsonProperty("maximize_debt_amount")]
        public decimal? MaximizeDebtAmount { get; set; }

        [JsonProperty("number_of_dependent")]
        public int? NumberOfDependent { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("tel")]
        public string Tel { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("tax_code")]
        public string TaxCode { get; set; }

        [JsonProperty("bank_account")]
        public string BankAccount { get; set; }

        [JsonProperty("bank_name")]
        public string BankName { get; set; }
    }

    /// <summary>
    /// Đơn vị tổ chức
    /// </summary>
    public class OrganizationUnit
    {
        [JsonProperty("organization_unit_id")]
        public Guid? OrganizationUnitId { get; set; }

        [JsonProperty("organization_unit_code")]
        public string OrganizationUnitCode { get; set; }

        [JsonProperty("organization_unit_name")]
        public string OrganizationUnitName { get; set; }

        [JsonProperty("parent_id")]
        public Guid? ParentId { get; set; }

        [JsonProperty("inactive")]
        public bool Inactive { get; set; }
    }
}
