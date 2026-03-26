using AMis.Lib;
using System;
using System.Web.UI;

namespace AMis.Web
{
    public partial class Default : Page
    {
        public bool IsConfigured { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            var config = AmisConfig.FromAppSettings();
            IsConfigured = config.IsValid();
        }
    }
}
