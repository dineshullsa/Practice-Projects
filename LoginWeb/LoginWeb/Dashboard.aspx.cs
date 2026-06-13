using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LoginWeb
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnsetup_Click(object sender, EventArgs e)
        {
            divsample.Style.Add(HtmlTextWriterStyle.Display,"block");
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            divsample.Style.Add(HtmlTextWriterStyle.Display, "none");
        }
    }
}