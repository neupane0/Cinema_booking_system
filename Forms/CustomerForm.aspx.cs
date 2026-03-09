using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace Application_Himal.Forms
{
    public partial class CustomerForm : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = "SELECT CUST_ID, CUST_NAME, PHONE, EMAIL, JOIN_DATE FROM CUSTOMER_3 ORDER BY CUST_ID";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    conn.Open();
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvCustomers.DataSource = dt;
                        gvCustomers.DataBind();
                    }
                }
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"INSERT INTO CUSTOMER_3 (CUST_ID, CUST_NAME, PHONE, EMAIL, JOIN_DATE) 
                               VALUES (CUSTOMER_SEQ.NEXTVAL, :name, :phone, :email, :joindate)";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtCustName.Text.Trim();
                    cmd.Parameters.Add(":phone", OracleDbType.Varchar2).Value = txtPhone.Text.Trim();
                    cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add(":joindate", OracleDbType.Date).Value = DateTime.Parse(txtJoinDate.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Customer inserted successfully.</span>";
            ClearForm();
            BindGrid();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"UPDATE CUSTOMER_3 SET CUST_NAME = :name, PHONE = :phone, 
                               EMAIL = :email, JOIN_DATE = :joindate WHERE CUST_ID = :id";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtCustName.Text.Trim();
                    cmd.Parameters.Add(":phone", OracleDbType.Varchar2).Value = txtPhone.Text.Trim();
                    cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add(":joindate", OracleDbType.Date).Value = DateTime.Parse(txtJoinDate.Text);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = int.Parse(hfCustId.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Customer updated successfully.</span>";
            ClearForm();
            BindGrid();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void gvCustomers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditRow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "SELECT CUST_ID, CUST_NAME, PHONE, EMAIL, JOIN_DATE FROM CUSTOMER_3 WHERE CUST_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfCustId.Value = reader["CUST_ID"].ToString();
                                txtCustName.Text = reader["CUST_NAME"].ToString();
                                txtPhone.Text = reader["PHONE"].ToString();
                                txtEmail.Text = reader["EMAIL"].ToString();
                                if (reader["JOIN_DATE"] != DBNull.Value)
                                    txtJoinDate.Text = Convert.ToDateTime(reader["JOIN_DATE"]).ToString("yyyy-MM-dd");
                            }
                        }
                    }
                }
                lblFormMode.Text = "Edit Customer";
                btnInsert.Visible = false;
                btnUpdate.Visible = true;
                btnCancel.Visible = true;
            }
            else if (e.CommandName == "DeleteRow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "DELETE FROM CUSTOMER_3 WHERE CUST_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                lblMessage.Text = "<span class='msg-success'>Customer deleted successfully.</span>";
                BindGrid();
            }
        }

        protected void gvCustomers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCustomers.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        private void ClearForm()
        {
            hfCustId.Value = "";
            txtCustName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtJoinDate.Text = "";
            lblFormMode.Text = "Add New Customer";
            btnInsert.Visible = true;
            btnUpdate.Visible = false;
            btnCancel.Visible = false;
        }
    }
}
