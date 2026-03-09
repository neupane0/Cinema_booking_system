using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace Application_Himal.Forms
{
    public partial class UserTicketForm : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCustomerDropdown();
            }
        }

        private void BindCustomerDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = "SELECT CUST_ID, CUST_NAME FROM CUSTOMER_3 ORDER BY CUST_NAME";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    ddlCustomer.DataSource = dt;
                    ddlCustomer.DataTextField = "CUST_NAME";
                    ddlCustomer.DataValueField = "CUST_ID";
                    ddlCustomer.DataBind();
                    ddlCustomer.Items.Insert(0, new ListItem("-- Select Customer --", ""));
                }
            }
        }

        protected void ddlCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCustomerData();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            if (string.IsNullOrEmpty(ddlCustomer.SelectedValue))
            {
                pnlCustomerInfo.Visible = false;
                pnlTickets.Visible = false;
                return;
            }

            int custId = int.Parse(ddlCustomer.SelectedValue);

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();

                // Load customer info
                using (OracleCommand cmd = new OracleCommand(
                    "SELECT CUST_ID, CUST_NAME, PHONE, EMAIL, JOIN_DATE FROM CUSTOMER_3 WHERE CUST_ID = :id", conn))
                {
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = custId;
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblCustId.Text = reader["CUST_ID"].ToString();
                            lblCustName.Text = reader["CUST_NAME"].ToString();
                            lblPhone.Text = reader["PHONE"].ToString();
                            lblEmail.Text = reader["EMAIL"].ToString();
                            lblJoinDate.Text = reader["JOIN_DATE"] != DBNull.Value
                                ? Convert.ToDateTime(reader["JOIN_DATE"]).ToString("dd-MMM-yyyy") : "";
                            pnlCustomerInfo.Visible = true;
                        }
                    }
                }

                // Load tickets from last 6 months
                string ticketSql = @"
                    SELECT t.TICKET_NO, t.TICKET_STATUS, m.MOVIE_TITLE, 
                           s.SHOW_DATE, s.SHOW_TIME, th.THEATRE_NAME, h.HALL_NAME,
                           'Row ' || se.ROW_NO || ' Seat ' || se.SEAT_NO AS SEAT_DISPLAY,
                           p.BASE_PRICE, b.BOOK_DATE, b.PAY_STATUS
                    FROM TICKET_3 t
                    JOIN BOOKING_3 b ON t.BOOKING_ID = b.BOOKING_ID
                    JOIN SHOW_3 s ON b.SHOW_ID = s.SHOW_ID
                    JOIN MOVIE_3 m ON s.MOVIE_ID = m.MOVIE_ID
                    JOIN HALL_3 h ON s.HALL_ID = h.HALL_ID
                    JOIN THEATRE_3 th ON h.THEATRE_ID = th.THEATRE_ID
                    JOIN SEAT_3 se ON t.SEAT_ID = se.SEAT_ID
                    JOIN PRICING_3 p ON t.PRICE_ID = p.PRICE_ID
                    WHERE b.CUST_ID = :custid
                      AND b.BOOK_DATE >= ADD_MONTHS(SYSDATE, -6)
                    ORDER BY b.BOOK_DATE DESC";

                using (OracleCommand cmd = new OracleCommand(ticketSql, conn))
                {
                    cmd.Parameters.Add(":custid", OracleDbType.Int32).Value = custId;
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    gvTickets.DataSource = dt;
                    gvTickets.DataBind();
                    pnlTickets.Visible = true;
                }
            }
        }

        protected void gvTickets_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTickets.PageIndex = e.NewPageIndex;
            LoadCustomerData();
        }
    }
}
