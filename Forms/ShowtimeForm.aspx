<%@ Page Title="Showtime Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ShowtimeForm.aspx.cs" Inherits="Application_Himal.Forms.ShowtimeForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

  <div class="page-header">
    <h2>Showtimes</h2>
        <p>Manage showtime schedules &mdash; Insert, Update, Delete</p>
    </div>

    <asp:Label ID="lblMessage" runat="server" />

    <div class="form-panel">
   <h3><asp:Label ID="lblFormMode" runat="server" Text="Add New Showtime" /></h3>
        <asp:HiddenField ID="hfShowId" runat="server" />
   <div class="form-group">
  <label>Show Time</label>
    <asp:TextBox ID="txtShowTime" runat="server" CssClass="form-control" TextMode="Time" />
   </div>
 <div class="form-group">
          <label>Show Date</label>
       <asp:TextBox ID="txtShowDate" runat="server" CssClass="form-control" TextMode="Date" />
    </div>
     <div class="form-group">
       <label>Show Type</label>
  <asp:TextBox ID="txtShowType" runat="server" CssClass="form-control" placeholder="e.g. Morning, Matinee, Evening, Night" />
 </div>
     <div class="form-group">
     <label>Language</label>
    <asp:TextBox ID="txtLanguage" runat="server" CssClass="form-control" placeholder="e.g. English, Hindi, Nepali" />
   </div>
     <div class="form-group">
  <label>Movie</label>
 <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-control" />
     </div>
  <div class="form-group">
          <label>Hall</label>
     <asp:DropDownList ID="ddlHall" runat="server" CssClass="form-control" />
       </div>
     <div class="btn-group">
   <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-info" OnClick="btnCancel_Click" Visible="false" />
      <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-warning" OnClick="btnUpdate_Click" Visible="false" />
   <asp:Button ID="btnInsert" runat="server" Text="&#10010; Insert" CssClass="btn btn-success" OnClick="btnInsert_Click" />
      </div>
  </div>

    <div class="form-panel">
  <h3>Showtime List</h3>
 <asp:GridView ID="gvShowtimes" runat="server" AutoGenerateColumns="False"
   CssClass="grid-table" AllowPaging="True" PageSize="10"
     OnPageIndexChanging="gvShowtimes_PageIndexChanging"
  OnRowCommand="gvShowtimes_RowCommand"
            DataKeyNames="SHOW_ID">
  <Columns>
  <asp:BoundField DataField="SHOW_ID" HeaderText="ID" ReadOnly="True" />
   <asp:BoundField DataField="SHOW_TIME" HeaderText="Time" />
   <asp:BoundField DataField="SHOW_DATE" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
     <asp:BoundField DataField="SHOW_TYPE" HeaderText="Type" />
    <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
    <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" />
  <asp:BoundField DataField="HALL_NAME" HeaderText="Hall" />
  <asp:TemplateField HeaderText="">
     <ItemTemplate>
     <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" CommandArgument='<%# Eval("SHOW_ID") %>' CssClass="btn btn-warning btn-icon" ToolTip="Edit" />
    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("SHOW_ID") %>' CssClass="btn btn-danger btn-icon" ToolTip="Delete" OnClientClick="return confirm('Delete this showtime?');" />
   </ItemTemplate>
      </asp:TemplateField>
    </Columns>
      <PagerStyle CssClass="pager-row" />
    <EmptyDataTemplate>
   <p style="padding:30px; text-align:center; color:#5a5a6e;">No showtimes found.</p>
   </EmptyDataTemplate>
        </asp:GridView>
    </div>

</asp:Content>
