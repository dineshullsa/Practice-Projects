using LoginWeb.LoginServiceRef;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LoginWeb
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string username = "";
            string password = "";
            if(!string.IsNullOrWhiteSpace(txtusername.Text))
                username = txtusername.Text;
            if(!string.IsNullOrWhiteSpace(txtpassword.Text))
                password = txtpassword.Text;

            if(username!= string.Empty && password != string.Empty)
            {
                Service1Client client = new Service1Client();
                bool result;
                result = client.GetLoginDetails(username,password);
                if (result) {
                    Response.Redirect("Dashboard.aspx");
                }
            }
        }
    }
}