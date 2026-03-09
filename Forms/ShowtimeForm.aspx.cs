using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace Application_Himal.Forms
{
    public partial class ShowtimeForm : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDropdowns();
                BindGrid();
            }
        }

        private void BindDropdowns()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();

                // Movie dropdown
                using (OracleCommand cmd = new OracleCommand("SELECT MOVIE_ID, MOVIE_TITLE FROM MOVIE_3 ORDER BY MOVIE_TITLE", conn))
                {
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlMovie.DataSource = dt;
                        ddlMovie.DataTextField = "MOVIE_TITLE";
                        ddlMovie.DataValueField = "MOVIE_ID";
                        ddlMovie.DataBind();
                        ddlMovie.Items.Insert(0, new ListItem("-- Select Movie --", ""));
                    }
                }

                // Hall dropdown (with theatre name)
                using (OracleCommand cmd = new OracleCommand(
                    "SELECT h.HALL_ID, h.HALL_NAME || ' (' || t.THEATRE_NAME || ')' AS HALL_DISPLAY FROM HALL_3 h JOIN THEATRE_3 t ON h.THEATRE_ID = t.THEATRE_ID ORDER BY t.THEATRE_NAME, h.HALL_NAME", conn))
                {
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlHall.DataSource = dt;
                        ddlHall.DataTextField = "HALL_DISPLAY";
                        ddlHall.DataValueField = "HALL_ID";
                        ddlHall.DataBind();
                        ddlHall.Items.Insert(0, new ListItem("-- Select Hall --", ""));
                    }
                }
            }
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"SELECT s.SHOW_ID, s.SHOW_TIME, s.SHOW_DATE, s.SHOW_TYPE, s.LANGUAGE,
                               m.MOVIE_TITLE, h.HALL_NAME
                               FROM SHOW_3 s 
                               JOIN MOVIE_3 m ON s.MOVIE_ID = m.MOVIE_ID 
                               JOIN HALL_3 h ON s.HALL_ID = h.HALL_ID 
                               ORDER BY s.SHOW_DATE DESC, s.SHOW_TIME";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    conn.Open();
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvShowtimes.DataSource = dt;
                        gvShowtimes.DataBind();
                    }
                }
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"INSERT INTO SHOW_3 (SHOW_ID, SHOW_TIME, SHOW_DATE, SHOW_TYPE, LANGUAGE, MOVIE_ID, HALL_ID) 
                               VALUES (SHOW_SEQ.NEXTVAL, :showtime, :showdate, :showtype, :lang, :movieid, :hallid)";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":showtime", OracleDbType.Varchar2).Value = txtShowTime.Text.Trim();
                    cmd.Parameters.Add(":showdate", OracleDbType.Date).Value = DateTime.Parse(txtShowDate.Text);
                    cmd.Parameters.Add(":showtype", OracleDbType.Varchar2).Value = txtShowType.Text.Trim();
                    cmd.Parameters.Add(":lang", OracleDbType.Varchar2).Value = txtLanguage.Text.Trim();
                    cmd.Parameters.Add(":movieid", OracleDbType.Int32).Value = int.Parse(ddlMovie.SelectedValue);
                    cmd.Parameters.Add(":hallid", OracleDbType.Int32).Value = int.Parse(ddlHall.SelectedValue);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Showtime inserted successfully.</span>";
            ClearForm();
            BindGrid();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"UPDATE SHOW_3 SET SHOW_TIME = :showtime, SHOW_DATE = :showdate, SHOW_TYPE = :showtype, 
                               LANGUAGE = :lang, MOVIE_ID = :movieid, HALL_ID = :hallid WHERE SHOW_ID = :id";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":showtime", OracleDbType.Varchar2).Value = txtShowTime.Text.Trim();
                    cmd.Parameters.Add(":showdate", OracleDbType.Date).Value = DateTime.Parse(txtShowDate.Text);
                    cmd.Parameters.Add(":showtype", OracleDbType.Varchar2).Value = txtShowType.Text.Trim();
                    cmd.Parameters.Add(":lang", OracleDbType.Varchar2).Value = txtLanguage.Text.Trim();
                    cmd.Parameters.Add(":movieid", OracleDbType.Int32).Value = int.Parse(ddlMovie.SelectedValue);
                    cmd.Parameters.Add(":hallid", OracleDbType.Int32).Value = int.Parse(ddlHall.SelectedValue);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = int.Parse(hfShowId.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Showtime updated successfully.</span>";
            ClearForm();
            BindGrid();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void gvShowtimes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditRow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "SELECT * FROM SHOW_3 WHERE SHOW_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfShowId.Value = reader["SHOW_ID"].ToString();
                                txtShowTime.Text = reader["SHOW_TIME"].ToString();
                                if (reader["SHOW_DATE"] != DBNull.Value)
                                    txtShowDate.Text = Convert.ToDateTime(reader["SHOW_DATE"]).ToString("yyyy-MM-dd");
                                txtShowType.Text = reader["SHOW_TYPE"].ToString();
                                txtLanguage.Text = reader["LANGUAGE"].ToString();
                                ddlMovie.SelectedValue = reader["MOVIE_ID"].ToString();
                                ddlHall.SelectedValue = reader["HALL_ID"].ToString();
                            }
                        }
                    }
                }
                lblFormMode.Text = "Edit Showtime";
                btnInsert.Visible = false;
                btnUpdate.Visible = true;
                btnCancel.Visible = true;
            }
            else if (e.CommandName == "DeleteRow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "DELETE FROM SHOW_3 WHERE SHOW_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                lblMessage.Text = "<span class='msg-success'>Showtime deleted successfully.</span>";
                BindGrid();
            }
        }

        protected void gvShowtimes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvShowtimes.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        private void ClearForm()
        {
            hfShowId.Value = "";
            txtShowTime.Text = "";
            txtShowDate.Text = "";
            txtShowType.Text = "";
            txtLanguage.Text = "";
            ddlMovie.SelectedIndex = 0;
            ddlHall.SelectedIndex = 0;
            lblFormMode.Text = "Add New Showtime";
            btnInsert.Visible = true;
            btnUpdate.Visible = false;
            btnCancel.Visible = false;
        }
    }
}
