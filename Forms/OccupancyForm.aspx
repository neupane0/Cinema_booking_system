<%@ Page Title="Seat Occupancy Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OccupancyForm.aspx.cs" Inherits="Application_Himal.Forms.OccupancyForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-header">
   <h2>Occupancy Report</h2>
   <p>Top 3 theatres with highest seat occupancy for a selected movie (PAID tickets only)</p>
    </div>

    <div class="filter-panel">
    <label>Select Movie:</label>
  <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlMovie_SelectedIndexChanged" />
   <asp:Button ID="btnSearch" runat="server" Text="Calculate" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
    </div>

<asp:Panel ID="pnlMovieInfo" runat="server" Visible="false">
 <div class="info-card">
    <h4>Movie Information</h4>
   <div class="info-row">
  <div class="info-item">
      <label>Movie Title</label>
     <span><asp:Label ID="lblMovieTitle" runat="server" /></span>
     </div>
    <div class="info-item">
    <label>Genre</label>
      <span><asp:Label ID="lblGenre" runat="server" /></span>
   </div>
  <div class="info-item">
  <label>Rating</label>
  <span><asp:Label ID="lblRating" runat="server" /></span>
    </div>
    <div class="info-item">
    <label>Release Date</label>
     <span><asp:Label ID="lblReleaseDate" runat="server" /></span>
     </div>
    </div>
    </div>
    </asp:Panel>

    <asp:Panel ID="pnlResults" runat="server" Visible="false">
     <div class="form-panel">
    <h3>Top 3 Theatres by Seat Occupancy</h3>
     <asp:GridView ID="gvOccupancy" runat="server" AutoGenerateColumns="False"
    CssClass="grid-table" OnRowDataBound="gvOccupancy_RowDataBound">
  <Columns>
          <asp:BoundField DataField="RANK_NO" HeaderText="#" />
    <asp:BoundField DataField="THEATRE_NAME" HeaderText="Theatre" />
      <asp:BoundField DataField="THEATRE_LOCATION" HeaderText="Location" />
   <asp:BoundField DataField="HALL_NAME" HeaderText="Hall" />
<asp:BoundField DataField="HALL_CAPACITY" HeaderText="Capacity" />
   <asp:BoundField DataField="PAID_TICKETS" HeaderText="Paid" />
     <asp:TemplateField HeaderText="Occupancy">
  <ItemTemplate>
 <div>
     <strong><%# Eval("OCCUPANCY_PCT", "{0:F2}") %>%</strong>
     </div>
  <div class="occupancy-bar-container">
  <div class="occupancy-bar" style='width:<%# Math.Min(Convert.ToDouble(Eval("OCCUPANCY_PCT")), 100) %>%'>
  <%# Eval("OCCUPANCY_PCT", "{0:F1}") %>%
        </div>
      </div>
     </ItemTemplate>
   </asp:TemplateField>
 </Columns>
    <EmptyDataTemplate>
 <p style="padding:30px; text-align:center; color:#5a5a6e;">No occupancy data found for this movie.</p>
    </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </asp:Panel>

</asp:Content>
