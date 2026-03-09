using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace Application_Himal.Forms
{
    public partial class TicketForm : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDropdowns();
                BindBookingGrid();
                BindTicketGrid();
            }
        }

        private void BindDropdowns()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();

                // Customer dropdown
                using (OracleCommand cmd = new OracleCommand("SELECT CUST_ID, CUST_NAME FROM CUSTOMER_3 ORDER BY CUST_NAME", conn))
                {
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    ddlCustomer.DataSource = dt;
                    ddlCustomer.DataTextField = "CUST_NAME";
                    ddlCustomer.DataValueField = "CUST_ID";
                    ddlCustomer.DataBind();
                    ddlCustomer.Items.Insert(0, new ListItem("-- Select Customer --", ""));
                }

                // Showtime dropdown
                using (OracleCommand cmd = new OracleCommand(
                    @"SELECT s.SHOW_ID, m.MOVIE_TITLE || ' - ' || TO_CHAR(s.SHOW_DATE, 'DD-MON-YYYY') || ' ' || s.SHOW_TIME AS SHOW_DISPLAY 
                      FROM SHOW_3 s JOIN MOVIE_3 m ON s.MOVIE_ID = m.MOVIE_ID ORDER BY s.SHOW_DATE DESC", conn))
                {
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    ddlShowtime.DataSource = dt;
                    ddlShowtime.DataTextField = "SHOW_DISPLAY";
                    ddlShowtime.DataValueField = "SHOW_ID";
                    ddlShowtime.DataBind();
                    ddlShowtime.Items.Insert(0, new ListItem("-- Select Showtime --", ""));
                }

                // Seat dropdown
                using (OracleCommand cmd = new OracleCommand(
                    @"SELECT s.SEAT_ID, 'Row ' || s.ROW_NO || ' Seat ' || s.SEAT_NO || ' (' || s.SEAT_TYPE || ') - ' || h.HALL_NAME AS SEAT_DISPLAY 
                      FROM SEAT_3 s JOIN HALL_3 h ON s.HALL_ID = h.HALL_ID ORDER BY h.HALL_NAME, s.ROW_NO, s.SEAT_NO", conn))
                {
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    ddlSeat.DataSource = dt;
                    ddlSeat.DataTextField = "SEAT_DISPLAY";
                    ddlSeat.DataValueField = "SEAT_ID";
                    ddlSeat.DataBind();
                    ddlSeat.Items.Insert(0, new ListItem("-- Select Seat --", ""));
                }

                // Pricing dropdown
                using (OracleCommand cmd = new OracleCommand(
                    @"SELECT PRICE_ID, 'Base: ' || BASE_PRICE || CASE WHEN IS_HOLIDAY = 'Y' THEN ' (Holiday)' ELSE '' END || 
                      CASE WHEN IS_NEW_RELEASE = 'Y' THEN ' (New Release)' ELSE '' END AS PRICE_DISPLAY 
                      FROM PRICING_3 ORDER BY BASE_PRICE", conn))
                {
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    ddlPricing.DataSource = dt;
                    ddlPricing.DataTextField = "PRICE_DISPLAY";
                    ddlPricing.DataValueField = "PRICE_ID";
                    ddlPricing.DataBind();
                    ddlPricing.Items.Insert(0, new ListItem("-- Select Pricing --", ""));
                }

                // Booking dropdown
                using (OracleCommand cmd = new OracleCommand(
                    @"SELECT b.BOOKING_ID, 'Booking #' || b.BOOKING_ID || ' - ' || c.CUST_NAME AS BOOK_DISPLAY 
                      FROM BOOKING_3 b JOIN CUSTOMER_3 c ON b.CUST_ID = c.CUST_ID ORDER BY b.BOOKING_ID DESC", conn))
                {
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    ddlBooking.DataSource = dt;
                    ddlBooking.DataTextField = "BOOK_DISPLAY";
                    ddlBooking.DataValueField = "BOOKING_ID";
                    ddlBooking.DataBind();
                    ddlBooking.Items.Insert(0, new ListItem("-- Select Booking --", ""));
                }
            }
        }

        #region Booking CRUD

        private void BindBookingGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"SELECT b.BOOKING_ID, c.CUST_NAME, 
                               m.MOVIE_TITLE || ' - ' || TO_CHAR(s.SHOW_DATE, 'DD-MON-YYYY') || ' ' || s.SHOW_TIME AS SHOW_DISPLAY,
                               b.BOOK_STATUS, b.BOOK_DATE, b.PAY_STATUS
                               FROM BOOKING_3 b 
                               JOIN CUSTOMER_3 c ON b.CUST_ID = c.CUST_ID
                               JOIN SHOW_3 s ON b.SHOW_ID = s.SHOW_ID
                               JOIN MOVIE_3 m ON s.MOVIE_ID = m.MOVIE_ID
                               ORDER BY b.BOOKING_ID DESC";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    gvBookings.DataSource = dt;
                    gvBookings.DataBind();
                }
            }
        }

        protected void btnInsertBooking_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"INSERT INTO BOOKING_3 (BOOKING_ID, BOOK_STATUS, BOOK_DATE, PAY_STATUS, SHOW_ID, CUST_ID) 
                               VALUES (BOOKING_SEQ.NEXTVAL, :status, :bookdate, :paystatus, :showid, :custid)";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = ddlBookStatus.SelectedValue;
                    cmd.Parameters.Add(":bookdate", OracleDbType.Date).Value = DateTime.Parse(txtBookDate.Text);
                    cmd.Parameters.Add(":paystatus", OracleDbType.Varchar2).Value = ddlPayStatus.SelectedValue;
                    cmd.Parameters.Add(":showid", OracleDbType.Int32).Value = int.Parse(ddlShowtime.SelectedValue);
                    cmd.Parameters.Add(":custid", OracleDbType.Int32).Value = int.Parse(ddlCustomer.SelectedValue);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Booking inserted successfully.</span>";
            ClearBookingForm();
            BindBookingGrid();
            BindDropdowns();
        }

        protected void btnUpdateBooking_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"UPDATE BOOKING_3 SET BOOK_STATUS = :status, BOOK_DATE = :bookdate, 
                               PAY_STATUS = :paystatus, SHOW_ID = :showid, CUST_ID = :custid WHERE BOOKING_ID = :id";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = ddlBookStatus.SelectedValue;
                    cmd.Parameters.Add(":bookdate", OracleDbType.Date).Value = DateTime.Parse(txtBookDate.Text);
                    cmd.Parameters.Add(":paystatus", OracleDbType.Varchar2).Value = ddlPayStatus.SelectedValue;
                    cmd.Parameters.Add(":showid", OracleDbType.Int32).Value = int.Parse(ddlShowtime.SelectedValue);
                    cmd.Parameters.Add(":custid", OracleDbType.Int32).Value = int.Parse(ddlCustomer.SelectedValue);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = int.Parse(hfBookingId.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Booking updated successfully.</span>";
            ClearBookingForm();
            BindBookingGrid();
            BindDropdowns();
        }

        protected void btnCancelBookingEdit_Click(object sender, EventArgs e)
        {
            ClearBookingForm();
        }

        protected void gvBookings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditRow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "SELECT * FROM BOOKING_3 WHERE BOOKING_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfBookingId.Value = reader["BOOKING_ID"].ToString();
                                ddlCustomer.SelectedValue = reader["CUST_ID"].ToString();
                                ddlShowtime.SelectedValue = reader["SHOW_ID"].ToString();
                                ddlBookStatus.SelectedValue = reader["BOOK_STATUS"].ToString();
                                if (reader["BOOK_DATE"] != DBNull.Value)
                                    txtBookDate.Text = Convert.ToDateTime(reader["BOOK_DATE"]).ToString("yyyy-MM-dd");
                                ddlPayStatus.SelectedValue = reader["PAY_STATUS"].ToString();
                            }
                        }
                    }
                }
                lblBookingMode.Text = "Edit Booking";
                btnInsertBooking.Visible = false;
                btnUpdateBooking.Visible = true;
                btnCancelBooking.Visible = true;
            }
            else if (e.CommandName == "DeleteRow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "DELETE FROM BOOKING_3 WHERE BOOKING_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                lblMessage.Text = "<span class='msg-success'>Booking deleted successfully.</span>";
                BindBookingGrid();
                BindDropdowns();
            }
        }

        protected void gvBookings_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBookings.PageIndex = e.NewPageIndex;
            BindBookingGrid();
        }

        private void ClearBookingForm()
        {
            hfBookingId.Value = "";
            ddlCustomer.SelectedIndex = 0;
            ddlShowtime.SelectedIndex = 0;
            ddlBookStatus.SelectedIndex = 0;
            txtBookDate.Text = "";
            ddlPayStatus.SelectedIndex = 0;
            lblBookingMode.Text = "Add New Booking";
            btnInsertBooking.Visible = true;
            btnUpdateBooking.Visible = false;
            btnCancelBooking.Visible = false;
        }

        #endregion

        #region Ticket CRUD

        private void BindTicketGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"SELECT t.TICKET_ID, t.TICKET_NO, t.TICKET_STATUS,
                               'Row ' || s.ROW_NO || ' Seat ' || s.SEAT_NO || ' (' || s.SEAT_TYPE || ')' AS SEAT_DISPLAY,
                               p.BASE_PRICE, t.BOOKING_ID
                               FROM TICKET_3 t 
                               JOIN SEAT_3 s ON t.SEAT_ID = s.SEAT_ID
                               JOIN PRICING_3 p ON t.PRICE_ID = p.PRICE_ID
                               ORDER BY t.TICKET_ID DESC";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    gvTickets.DataSource = dt;
                    gvTickets.DataBind();
                }
            }
        }

        protected void btnInsertTicket_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"INSERT INTO TICKET_3 (TICKET_ID, TICKET_NO, TICKET_STATUS, SEAT_ID, PRICE_ID, BOOKING_ID) 
                               VALUES (TICKET_SEQ.NEXTVAL, :ticketno, :status, :seatid, :priceid, :bookingid)";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":ticketno", OracleDbType.Varchar2).Value = txtTicketNo.Text.Trim();
                    cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = ddlTicketStatus.SelectedValue;
                    cmd.Parameters.Add(":seatid", OracleDbType.Int32).Value = int.Parse(ddlSeat.SelectedValue);
                    cmd.Parameters.Add(":priceid", OracleDbType.Int32).Value = int.Parse(ddlPricing.SelectedValue);
                    cmd.Parameters.Add(":bookingid", OracleDbType.Int32).Value = int.Parse(ddlBooking.SelectedValue);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Ticket inserted successfully.</span>";
            ClearTicketForm();
            BindTicketGrid();
        }

        protected void btnUpdateTicket_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"UPDATE TICKET_3 SET TICKET_NO = :ticketno, TICKET_STATUS = :status, 
                               SEAT_ID = :seatid, PRICE_ID = :priceid, BOOKING_ID = :bookingid WHERE TICKET_ID = :id";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":ticketno", OracleDbType.Varchar2).Value = txtTicketNo.Text.Trim();
                    cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = ddlTicketStatus.SelectedValue;
                    cmd.Parameters.Add(":seatid", OracleDbType.Int32).Value = int.Parse(ddlSeat.SelectedValue);
                    cmd.Parameters.Add(":priceid", OracleDbType.Int32).Value = int.Parse(ddlPricing.SelectedValue);
                    cmd.Parameters.Add(":bookingid", OracleDbType.Int32).Value = int.Parse(ddlBooking.SelectedValue);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = int.Parse(hfTicketId.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Ticket updated successfully.</span>";
            ClearTicketForm();
            BindTicketGrid();
        }

        protected void btnCancelTicketEdit_Click(object sender, EventArgs e)
        {
            ClearTicketForm();
        }

        protected void gvTickets_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditTicket")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "SELECT * FROM TICKET_3 WHERE TICKET_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfTicketId.Value = reader["TICKET_ID"].ToString();
                                txtTicketNo.Text = reader["TICKET_NO"].ToString();
                                ddlTicketStatus.SelectedValue = reader["TICKET_STATUS"].ToString();
                                ddlSeat.SelectedValue = reader["SEAT_ID"].ToString();
                                ddlPricing.SelectedValue = reader["PRICE_ID"].ToString();
                                ddlBooking.SelectedValue = reader["BOOKING_ID"].ToString();
                            }
                        }
                    }
                }
                lblTicketMode.Text = "Edit Ticket";
                btnInsertTicket.Visible = false;
                btnUpdateTicket.Visible = true;
                btnCancelTicket.Visible = true;
            }
            else if (e.CommandName == "DeleteTicket")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "DELETE FROM TICKET_3 WHERE TICKET_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                lblMessage.Text = "<span class='msg-success'>Ticket deleted successfully.</span>";
                BindTicketGrid();
            }
        }

        protected void gvTickets_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTickets.PageIndex = e.NewPageIndex;
            BindTicketGrid();
        }

        private void ClearTicketForm()
        {
            hfTicketId.Value = "";
            txtTicketNo.Text = "";
            ddlTicketStatus.SelectedIndex = 0;
            ddlSeat.SelectedIndex = 0;
            ddlPricing.SelectedIndex = 0;
            ddlBooking.SelectedIndex = 0;
            lblTicketMode.Text = "Add New Ticket";
            btnInsertTicket.Visible = true;
            btnUpdateTicket.Visible = false;
            btnCancelTicket.Visible = false;
        }

        #endregion
    }
}
