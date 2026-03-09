using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace Application_Himal.Forms
{
    public partial class OccupancyForm : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindMovieDropdown();
            }
        }

        private void BindMovieDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = "SELECT MOVIE_ID, MOVIE_TITLE FROM MOVIE_3 ORDER BY MOVIE_TITLE";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    ddlMovie.DataSource = dt;
                    ddlMovie.DataTextField = "MOVIE_TITLE";
                    ddlMovie.DataValueField = "MOVIE_ID";
                    ddlMovie.DataBind();
                    ddlMovie.Items.Insert(0, new ListItem("-- Select Movie --", ""));
                }
            }
        }

        protected void ddlMovie_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOccupancyData();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadOccupancyData();
        }

        private void LoadOccupancyData()
        {
            if (string.IsNullOrEmpty(ddlMovie.SelectedValue))
            {
                pnlMovieInfo.Visible = false;
                pnlResults.Visible = false;
                return;
            }

            int movieId = int.Parse(ddlMovie.SelectedValue);

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();

                // Load movie info
                using (OracleCommand cmd = new OracleCommand(
                    "SELECT MOVIE_TITLE, GENRE, RATING, RELEASE_DATE FROM MOVIE_3 WHERE MOVIE_ID = :id", conn))
                {
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = movieId;
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblMovieTitle.Text = reader["MOVIE_TITLE"].ToString();
                            lblGenre.Text = reader["GENRE"].ToString();
                            lblRating.Text = reader["RATING"].ToString();
                            lblReleaseDate.Text = reader["RELEASE_DATE"] != DBNull.Value
                                ? Convert.ToDateTime(reader["RELEASE_DATE"]).ToString("dd-MMM-yyyy") : "";
                            pnlMovieInfo.Visible = true;
                        }
                    }
                }

                // Calculate occupancy: (Paid tickets / Hall capacity) × 100
                // Only count PAID tickets (exclude booked/cancelled)
                // Show top 3 theatres with highest occupancy
                string occupancySql = @"
                    SELECT * FROM (
                        SELECT 
                            ROWNUM AS RANK_NO,
                            THEATRE_NAME,
                            THEATRE_LOCATION,
                            HALL_NAME,
                            HALL_CAPACITY,
                            PAID_TICKETS,
                            OCCUPANCY_PCT
                        FROM (
                            SELECT 
                                th.THEATRE_NAME,
                                th.THEATRE_LOCATION,
                                h.HALL_NAME,
                                h.HALL_CAPACITY,
                                COUNT(t.TICKET_ID) AS PAID_TICKETS,
                                ROUND((COUNT(t.TICKET_ID) / h.HALL_CAPACITY) * 100, 2) AS OCCUPANCY_PCT
                            FROM TICKET_3 t
                            JOIN BOOKING_3 b ON t.BOOKING_ID = b.BOOKING_ID
                            JOIN SHOW_3 s ON b.SHOW_ID = s.SHOW_ID
                            JOIN HALL_3 h ON s.HALL_ID = h.HALL_ID
                            JOIN THEATRE_3 th ON h.THEATRE_ID = th.THEATRE_ID
                            WHERE s.MOVIE_ID = :movieid
                              AND UPPER(b.PAY_STATUS) = 'PAID'
                            GROUP BY th.THEATRE_NAME, th.THEATRE_LOCATION, h.HALL_NAME, h.HALL_CAPACITY
                            ORDER BY OCCUPANCY_PCT DESC
                        )
                    ) WHERE RANK_NO <= 3";

                using (OracleCommand cmd = new OracleCommand(occupancySql, conn))
                {
                    cmd.Parameters.Add(":movieid", OracleDbType.Int32).Value = movieId;
                    DataTable dt = new DataTable();
                    new OracleDataAdapter(cmd).Fill(dt);
                    gvOccupancy.DataSource = dt;
                    gvOccupancy.DataBind();
                    pnlResults.Visible = true;
                }
            }
        }

        protected void gvOccupancy_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Highlight top performers with different colors
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int rank = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RANK_NO"));
                switch (rank)
                {
                    case 1:
                        e.Row.Style["border-left"] = "4px solid #ffd700"; // Gold
                        break;
                    case 2:
                        e.Row.Style["border-left"] = "4px solid #c0c0c0"; // Silver
                        break;
                    case 3:
                        e.Row.Style["border-left"] = "4px solid #cd7f32"; // Bronze
                        break;
                }
            }
        }
    }
}
