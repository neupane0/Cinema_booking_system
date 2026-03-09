using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace Application_Himal.Forms
{
    public partial class TheatreMovieForm : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTheatreDropdown();
            }
        }

        private void BindTheatreDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = "SELECT THEATRE_ID, THEATRE_NAME FROM THEATRE_3 ORDER BY THEATRE_NAME";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    ddlTheatre.DataSource = dt;
                    ddlTheatre.DataTextField = "THEATRE_NAME";
                    ddlTheatre.DataValueField = "THEATRE_ID";
                    ddlTheatre.DataBind();
                    ddlTheatre.Items.Insert(0, new ListItem("-- Select Theatre --", ""));
                }
            }
        }

        protected void ddlTheatre_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTheatreData();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadTheatreData();
        }

        private void LoadTheatreData()
        {
            if (string.IsNullOrEmpty(ddlTheatre.SelectedValue))
            {
                pnlTheatreInfo.Visible = false;
                pnlSchedule.Visible = false;
                return;
            }

            int theatreId = int.Parse(ddlTheatre.SelectedValue);

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();

                // Load theatre info
                using (OracleCommand cmd = new OracleCommand(
                    "SELECT THEATRE_NAME, THEATRE_LOCATION, THEATRE_EMAIL, TOTAL_HALLS FROM THEATRE_3 WHERE THEATRE_ID = :id", conn))
                {
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = theatreId;
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTheatreName.Text = reader["THEATRE_NAME"].ToString();
                            lblLocation.Text = reader["THEATRE_LOCATION"].ToString();
                            lblTheatreEmail.Text = reader["THEATRE_EMAIL"].ToString();
                            lblTotalHalls.Text = reader["TOTAL_HALLS"].ToString();
                            pnlTheatreInfo.Visible = true;
                        }
                    }
                }

                // Load movies and showtimes for the theatre
                string scheduleSql = @"
                    SELECT m.MOVIE_TITLE, m.GENRE, m.RATING, 
                           h.HALL_NAME, h.HALL_TYPE,
                           s.SHOW_DATE, s.SHOW_TIME, s.SHOW_TYPE, s.LANGUAGE
                    FROM SHOW_3 s
                    JOIN MOVIE_3 m ON s.MOVIE_ID = m.MOVIE_ID
                    JOIN HALL_3 h ON s.HALL_ID = h.HALL_ID
                    JOIN THEATRE_3 t ON h.THEATRE_ID = t.THEATRE_ID
                    WHERE t.THEATRE_ID = :theatreid
                    ORDER BY s.SHOW_DATE DESC, s.SHOW_TIME, m.MOVIE_TITLE";

                using (OracleCommand cmd = new OracleCommand(scheduleSql, conn))
                {
                    cmd.Parameters.Add(":theatreid", OracleDbType.Int32).Value = theatreId;
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    gvSchedule.DataSource = dt;
                    gvSchedule.DataBind();
                    pnlSchedule.Visible = true;
                }
            }
        }

        protected void gvSchedule_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSchedule.PageIndex = e.NewPageIndex;
            LoadTheatreData();
        }
    }
}
