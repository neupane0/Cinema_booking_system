using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace Application_Himal.Forms
{
    public partial class MovieForm : Page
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
                string sql = "SELECT MOVIE_ID, MOVIE_TITLE, GENRE, RELEASE_DATE, RATING FROM MOVIE_3 ORDER BY MOVIE_ID";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    conn.Open();
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvMovies.DataSource = dt;
                        gvMovies.DataBind();
                    }
                }
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"INSERT INTO MOVIE_3 (MOVIE_ID, MOVIE_TITLE, GENRE, RELEASE_DATE, RATING) 
                               VALUES (MOVIE_SEQ.NEXTVAL, :title, :genre, :reldate, :rating)";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":title", OracleDbType.Varchar2).Value = txtMovieTitle.Text.Trim();
                    cmd.Parameters.Add(":genre", OracleDbType.Varchar2).Value = txtGenre.Text.Trim();
                    cmd.Parameters.Add(":reldate", OracleDbType.Date).Value = DateTime.Parse(txtReleaseDate.Text);
                    cmd.Parameters.Add(":rating", OracleDbType.Varchar2).Value = txtRating.Text.Trim();
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Movie inserted successfully.</span>";
            ClearForm();
            BindGrid();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"UPDATE MOVIE_3 SET MOVIE_TITLE = :title, GENRE = :genre, 
                               RELEASE_DATE = :reldate, RATING = :rating WHERE MOVIE_ID = :id";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":title", OracleDbType.Varchar2).Value = txtMovieTitle.Text.Trim();
                    cmd.Parameters.Add(":genre", OracleDbType.Varchar2).Value = txtGenre.Text.Trim();
                    cmd.Parameters.Add(":reldate", OracleDbType.Date).Value = DateTime.Parse(txtReleaseDate.Text);
                    cmd.Parameters.Add(":rating", OracleDbType.Varchar2).Value = txtRating.Text.Trim();
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = int.Parse(hfMovieId.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Movie updated successfully.</span>";
            ClearForm();
            BindGrid();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void gvMovies_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditRow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "SELECT MOVIE_ID, MOVIE_TITLE, GENRE, RELEASE_DATE, RATING FROM MOVIE_3 WHERE MOVIE_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfMovieId.Value = reader["MOVIE_ID"].ToString();
                                txtMovieTitle.Text = reader["MOVIE_TITLE"].ToString();
                                txtGenre.Text = reader["GENRE"].ToString();
                                if (reader["RELEASE_DATE"] != DBNull.Value)
                                    txtReleaseDate.Text = Convert.ToDateTime(reader["RELEASE_DATE"]).ToString("yyyy-MM-dd");
                                txtRating.Text = reader["RATING"].ToString();
                            }
                        }
                    }
                }
                lblFormMode.Text = "Edit Movie";
                btnInsert.Visible = false;
                btnUpdate.Visible = true;
                btnCancel.Visible = true;
            }
            else if (e.CommandName == "DeleteRow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "DELETE FROM MOVIE_3 WHERE MOVIE_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                lblMessage.Text = "<span class='msg-success'>Movie deleted successfully.</span>";
                BindGrid();
            }
        }

        protected void gvMovies_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMovies.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        private void ClearForm()
        {
            hfMovieId.Value = "";
            txtMovieTitle.Text = "";
            txtGenre.Text = "";
            txtReleaseDate.Text = "";
            txtRating.Text = "";
            lblFormMode.Text = "Add New Movie";
            btnInsert.Visible = true;
            btnUpdate.Visible = false;
            btnCancel.Visible = false;
        }
    }
}
