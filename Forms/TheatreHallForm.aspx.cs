using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace Application_Himal.Forms
{
    public partial class TheatreHallForm : Page
    {
        private string connStr = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTheatreGrid();
                BindHallGrid();
                BindTheatreDropdown();
            }
        }

        #region Theatre CRUD

        private void BindTheatreGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = "SELECT THEATRE_ID, THEATRE_NAME, THEATRE_LOCATION, THEATRE_EMAIL, TOTAL_HALLS FROM THEATRE_3 ORDER BY THEATRE_ID";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    conn.Open();
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvTheatres.DataSource = dt;
                        gvTheatres.DataBind();
                    }
                }
            }
        }

        protected void btnInsertTheatre_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"INSERT INTO THEATRE_3 (THEATRE_ID, THEATRE_NAME, THEATRE_LOCATION, THEATRE_EMAIL, TOTAL_HALLS) 
                               VALUES (THEATRE_SEQ.NEXTVAL, :name, :location, :email, :halls)";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtTheatreName.Text.Trim();
                    cmd.Parameters.Add(":location", OracleDbType.Varchar2).Value = txtLocation.Text.Trim();
                    cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = txtTheatreEmail.Text.Trim();
                    cmd.Parameters.Add(":halls", OracleDbType.Int32).Value = int.Parse(txtTotalHalls.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Theatre inserted successfully.</span>";
            ClearTheatreForm();
            BindTheatreGrid();
            BindTheatreDropdown();
        }

        protected void btnUpdateTheatre_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"UPDATE THEATRE_3 SET THEATRE_NAME = :name, THEATRE_LOCATION = :location, 
                               THEATRE_EMAIL = :email, TOTAL_HALLS = :halls WHERE THEATRE_ID = :id";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtTheatreName.Text.Trim();
                    cmd.Parameters.Add(":location", OracleDbType.Varchar2).Value = txtLocation.Text.Trim();
                    cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = txtTheatreEmail.Text.Trim();
                    cmd.Parameters.Add(":halls", OracleDbType.Int32).Value = int.Parse(txtTotalHalls.Text);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = int.Parse(hfTheatreId.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Theatre updated successfully.</span>";
            ClearTheatreForm();
            BindTheatreGrid();
            BindTheatreDropdown();
        }

        protected void btnCancelTheatre_Click(object sender, EventArgs e)
        {
            ClearTheatreForm();
        }

        protected void gvTheatres_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditRow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "SELECT * FROM THEATRE_3 WHERE THEATRE_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfTheatreId.Value = reader["THEATRE_ID"].ToString();
                                txtTheatreName.Text = reader["THEATRE_NAME"].ToString();
                                txtLocation.Text = reader["THEATRE_LOCATION"].ToString();
                                txtTheatreEmail.Text = reader["THEATRE_EMAIL"].ToString();
                                txtTotalHalls.Text = reader["TOTAL_HALLS"].ToString();
                            }
                        }
                    }
                }
                lblTheatreMode.Text = "Edit Theatre";
                btnInsertTheatre.Visible = false;
                btnUpdateTheatre.Visible = true;
                btnCancelTheatre.Visible = true;
            }
            else if (e.CommandName == "DeleteRow")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "DELETE FROM THEATRE_3 WHERE THEATRE_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                lblMessage.Text = "<span class='msg-success'>Theatre deleted successfully.</span>";
                BindTheatreGrid();
                BindTheatreDropdown();
            }
        }

        protected void gvTheatres_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTheatres.PageIndex = e.NewPageIndex;
            BindTheatreGrid();
        }

        private void ClearTheatreForm()
        {
            hfTheatreId.Value = "";
            txtTheatreName.Text = "";
            txtLocation.Text = "";
            txtTheatreEmail.Text = "";
            txtTotalHalls.Text = "";
            lblTheatreMode.Text = "Add New Theatre";
            btnInsertTheatre.Visible = true;
            btnUpdateTheatre.Visible = false;
            btnCancelTheatre.Visible = false;
        }

        #endregion

        #region Hall CRUD

        private void BindTheatreDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = "SELECT THEATRE_ID, THEATRE_NAME FROM THEATRE_3 ORDER BY THEATRE_NAME";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    conn.Open();
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ddlTheatre.DataSource = dt;
                        ddlTheatre.DataTextField = "THEATRE_NAME";
                        ddlTheatre.DataValueField = "THEATRE_ID";
                        ddlTheatre.DataBind();
                        ddlTheatre.Items.Insert(0, new ListItem("-- Select Theatre --", ""));
                    }
                }
            }
        }

        private void BindHallGrid()
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"SELECT h.HALL_ID, h.HALL_NAME, h.HALL_CAPACITY, h.HALL_NO, h.HALL_TYPE, t.THEATRE_NAME 
                               FROM HALL_3 h JOIN THEATRE_3 t ON h.THEATRE_ID = t.THEATRE_ID ORDER BY h.HALL_ID";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    conn.Open();
                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvHalls.DataSource = dt;
                        gvHalls.DataBind();
                    }
                }
            }
        }

        protected void btnInsertHall_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"INSERT INTO HALL_3 (HALL_ID, HALL_NAME, HALL_CAPACITY, HALL_NO, HALL_TYPE, THEATRE_ID) 
                               VALUES (HALL_SEQ.NEXTVAL, :name, :capacity, :hallno, :type, :theatreid)";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtHallName.Text.Trim();
                    cmd.Parameters.Add(":capacity", OracleDbType.Int32).Value = int.Parse(txtHallCapacity.Text);
                    cmd.Parameters.Add(":hallno", OracleDbType.Int32).Value = int.Parse(txtHallNo.Text);
                    cmd.Parameters.Add(":type", OracleDbType.Varchar2).Value = txtHallType.Text.Trim();
                    cmd.Parameters.Add(":theatreid", OracleDbType.Int32).Value = int.Parse(ddlTheatre.SelectedValue);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Hall inserted successfully.</span>";
            ClearHallForm();
            BindHallGrid();
        }

        protected void btnUpdateHall_Click(object sender, EventArgs e)
        {
            using (OracleConnection conn = new OracleConnection(connStr))
            {
                string sql = @"UPDATE HALL_3 SET HALL_NAME = :name, HALL_CAPACITY = :capacity, 
                               HALL_NO = :hallno, HALL_TYPE = :type, THEATRE_ID = :theatreid WHERE HALL_ID = :id";
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtHallName.Text.Trim();
                    cmd.Parameters.Add(":capacity", OracleDbType.Int32).Value = int.Parse(txtHallCapacity.Text);
                    cmd.Parameters.Add(":hallno", OracleDbType.Int32).Value = int.Parse(txtHallNo.Text);
                    cmd.Parameters.Add(":type", OracleDbType.Varchar2).Value = txtHallType.Text.Trim();
                    cmd.Parameters.Add(":theatreid", OracleDbType.Int32).Value = int.Parse(ddlTheatre.SelectedValue);
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = int.Parse(hfHallId.Value);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            lblMessage.Text = "<span class='msg-success'>Hall updated successfully.</span>";
            ClearHallForm();
            BindHallGrid();
        }

        protected void btnCancelHall_Click(object sender, EventArgs e)
        {
            ClearHallForm();
        }

        protected void gvHalls_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditHall")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "SELECT * FROM HALL_3 WHERE HALL_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfHallId.Value = reader["HALL_ID"].ToString();
                                txtHallName.Text = reader["HALL_NAME"].ToString();
                                txtHallCapacity.Text = reader["HALL_CAPACITY"].ToString();
                                txtHallNo.Text = reader["HALL_NO"].ToString();
                                txtHallType.Text = reader["HALL_TYPE"].ToString();
                                ddlTheatre.SelectedValue = reader["THEATRE_ID"].ToString();
                            }
                        }
                    }
                }
                lblHallMode.Text = "Edit Hall";
                btnInsertHall.Visible = false;
                btnUpdateHall.Visible = true;
                btnCancelHall.Visible = true;
            }
            else if (e.CommandName == "DeleteHall")
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    string sql = "DELETE FROM HALL_3 WHERE HALL_ID = :id";
                    using (OracleCommand cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                lblMessage.Text = "<span class='msg-success'>Hall deleted successfully.</span>";
                BindHallGrid();
            }
        }

        protected void gvHalls_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvHalls.PageIndex = e.NewPageIndex;
            BindHallGrid();
        }

        private void ClearHallForm()
        {
            hfHallId.Value = "";
            txtHallName.Text = "";
            txtHallCapacity.Text = "";
            txtHallNo.Text = "";
            txtHallType.Text = "";
            ddlTheatre.SelectedIndex = 0;
            lblHallMode.Text = "Add New Hall";
            btnInsertHall.Visible = true;
            btnUpdateHall.Visible = false;
            btnCancelHall.Visible = false;
        }

        #endregion
    }
}
