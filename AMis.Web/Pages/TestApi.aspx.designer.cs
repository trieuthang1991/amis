namespace AMis.Web.Pages
{
    public partial class TestApi
    {
        protected global::System.Web.UI.HtmlControls.HtmlForm form1;
        protected global::System.Web.UI.WebControls.Panel pnlMessage;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl divAlert;
        protected global::System.Web.UI.WebControls.Literal litMessage;

        // Auth
        protected global::System.Web.UI.WebControls.Button btnAuth;
        protected global::System.Web.UI.WebControls.Panel pnlAuthResult;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl divAuthStatus;
        protected global::System.Web.UI.WebControls.Literal litAuthStatus;
        protected global::System.Web.UI.WebControls.Literal litAuthJson;

        // Accounts
        protected global::System.Web.UI.WebControls.TextBox txtAccSkip;
        protected global::System.Web.UI.WebControls.TextBox txtAccTake;
        protected global::System.Web.UI.WebControls.TextBox txtAccSyncTime;
        protected global::System.Web.UI.WebControls.Button btnGetAccounts;
        protected global::System.Web.UI.WebControls.Panel pnlAccountResult;
        protected global::System.Web.UI.WebControls.Literal litAccountCount;
        protected global::System.Web.UI.WebControls.GridView gvAccounts;
        protected global::System.Web.UI.WebControls.Literal litAccountJson;

        // Org Units
        protected global::System.Web.UI.WebControls.TextBox txtOrgSkip;
        protected global::System.Web.UI.WebControls.TextBox txtOrgTake;
        protected global::System.Web.UI.WebControls.Button btnGetOrgs;
        protected global::System.Web.UI.WebControls.Panel pnlOrgResult;
        protected global::System.Web.UI.WebControls.Literal litOrgCount;
        protected global::System.Web.UI.WebControls.GridView gvOrgs;
        protected global::System.Web.UI.WebControls.Literal litOrgJson;

        // Save Dictionary
        protected global::System.Web.UI.WebControls.TextBox txtNewCode;
        protected global::System.Web.UI.WebControls.TextBox txtNewName;
        protected global::System.Web.UI.WebControls.DropDownList ddlObjectType;
        protected global::System.Web.UI.WebControls.CheckBox chkCustomer;
        protected global::System.Web.UI.WebControls.CheckBox chkVendor;
        protected global::System.Web.UI.WebControls.CheckBox chkEmployee;
        protected global::System.Web.UI.WebControls.TextBox txtNewEmail;
        protected global::System.Web.UI.WebControls.TextBox txtNewTel;
        protected global::System.Web.UI.WebControls.Button btnSaveDict;
        protected global::System.Web.UI.WebControls.Panel pnlSaveDictResult;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl divSaveDictStatus;
        protected global::System.Web.UI.WebControls.Literal litSaveDictStatus;
        protected global::System.Web.UI.WebControls.Literal litSaveDictJson;

        // Save Voucher
        protected global::System.Web.UI.WebControls.TextBox txtVoucherNo;
        protected global::System.Web.UI.WebControls.TextBox txtVoucherDate;
        protected global::System.Web.UI.WebControls.TextBox txtVoucherDesc;
        protected global::System.Web.UI.WebControls.TextBox txtDebitAcc;
        protected global::System.Web.UI.WebControls.TextBox txtCreditAcc;
        protected global::System.Web.UI.WebControls.TextBox txtAmount;
        protected global::System.Web.UI.WebControls.Button btnSaveVoucher;
        protected global::System.Web.UI.WebControls.Panel pnlVoucherResult;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl divVoucherStatus;
        protected global::System.Web.UI.WebControls.Literal litVoucherStatus;
        protected global::System.Web.UI.WebControls.Literal litVoucherReqJson;
        protected global::System.Web.UI.WebControls.Literal litVoucherResJson;
    }
}
