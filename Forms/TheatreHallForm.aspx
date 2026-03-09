<%@ Page Title="Theatre & Hall Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheatreHallForm.aspx.cs" Inherits="Application_Himal.Forms.TheatreHallForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-header">
  <h2>Theatres &amp; Halls</h2>
    <p>Manage theatre and hall information &mdash; Insert, Update, Delete</p>
    </div>

    <asp:Label ID="lblMessage" runat="server" />

    <!-- Theatre Section -->
    <div class="form-panel">
  <h3><asp:Label ID="lblTheatreMode" runat="server" Text="Add New Theatre" /></h3>
        <asp:HiddenField ID="hfTheatreId" runat="server" />
    <div class="form-group">
  <label>Theatre Name</label>
 <asp:TextBox ID="txtTheatreName" runat="server" CssClass="form-control" placeholder="Enter theatre name" />
        </div>
        <div class="form-group">
          <label>Location</label>
  <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" placeholder="Enter location" />
        </div>
      <div class="form-group">
   <label>Email</label>
       <asp:TextBox ID="txtTheatreEmail" runat="server" CssClass="form-control" placeholder="Enter theatre email" />
        </div>
    <div class="form-group">
      <label>Total Halls</label>
    <asp:TextBox ID="txtTotalHalls" runat="server" CssClass="form-control" TextMode="Number" placeholder="Enter number of halls" />
   </div>
        <div class="btn-group">
       <asp:Button ID="btnCancelTheatre" runat="server" Text="Cancel" CssClass="btn btn-info" OnClick="btnCancelTheatre_Click" Visible="false" />
        <asp:Button ID="btnUpdateTheatre" runat="server" Text="Update Theatre" CssClass="btn btn-warning" OnClick="btnUpdateTheatre_Click" Visible="false" />
       <asp:Button ID="btnInsertTheatre" runat="server" Text="&#10010; Insert Theatre" CssClass="btn btn-success" OnClick="btnInsertTheatre_Click" />
    </div>
 </div>

    <div class="form-panel">
 <h3>Theatre List</h3>
      <asp:GridView ID="gvTheatres" runat="server" AutoGenerateColumns="False"
 CssClass="grid-table" AllowPaging="True" PageSize="10"
            OnPageIndexChanging="gvTheatres_PageIndexChanging"
        OnRowCommand="gvTheatres_RowCommand"
            DataKeyNames="THEATRE_ID">
        <Columns>
    <asp:BoundField DataField="THEATRE_ID" HeaderText="ID" ReadOnly="True" />
       <asp:BoundField DataField="THEATRE_NAME" HeaderText="Name" />
   <asp:BoundField DataField="THEATRE_LOCATION" HeaderText="Location" />
   <asp:BoundField DataField="THEATRE_EMAIL" HeaderText="Email" />
  <asp:BoundField DataField="TOTAL_HALLS" HeaderText="Halls" />
  <asp:TemplateField HeaderText="">
   <ItemTemplate>
      <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" CommandArgument='<%# Eval("THEATRE_ID") %>' CssClass="btn btn-warning btn-icon" ToolTip="Edit" />
      <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("THEATRE_ID") %>' CssClass="btn btn-danger btn-icon" ToolTip="Delete" OnClientClick="return confirm('Delete this theatre?');" />
 </ItemTemplate>
         </asp:TemplateField>
  </Columns>
     <PagerStyle CssClass="pager-row" />
          <EmptyDataTemplate>
    <p style="padding:30px; text-align:center; color:#5a5a6e;">No theatres found.</p>
   </EmptyDataTemplate>
        </asp:GridView>
    </div>

   <hr class="section-divider" />

    <!-- Hall Section -->
    <div class="form-panel">
        <h3><asp:Label ID="lblHallMode" runat="server" Text="Add New Hall" /></h3>
<asp:HiddenField ID="hfHallId" runat="server" />
   <div class="form-group">
            <label>Hall Name</label>
    <asp:TextBox ID="txtHallName" runat="server" CssClass="form-control" placeholder="Enter hall name" />
    </div>
  <div class="form-group">
      <label>Hall Capacity</label>
 <asp:TextBox ID="txtHallCapacity" runat="server" CssClass="form-control" TextMode="Number" placeholder="Enter hall capacity" />
   </div>
  <div class="form-group">
<label>Hall Number</label>
        <asp:TextBox ID="txtHallNo" runat="server" CssClass="form-control" TextMode="Number" placeholder="Enter hall number" />
        </div>
        <div class="form-group">
       <label>Hall Type</label>
 <asp:TextBox ID="txtHallType" runat="server" CssClass="form-control" placeholder="e.g. Standard, IMAX, VIP" />
     </div>
     <div class="form-group">
   <label>Theatre</label>
  <asp:DropDownList ID="ddlTheatre" runat="server" CssClass="form-control" />
        </div>
        <div class="btn-group">
 <asp:Button ID="btnCancelHall" runat="server" Text="Cancel" CssClass="btn btn-info" OnClick="btnCancelHall_Click" Visible="false" />
     <asp:Button ID="btnUpdateHall" runat="server" Text="Update Hall" CssClass="btn btn-warning" OnClick="btnUpdateHall_Click" Visible="false" />
        <asp:Button ID="btnInsertHall" runat="server" Text="&#10010; Insert Hall" CssClass="btn btn-success" OnClick="btnInsertHall_Click" />
        </div>
   </div>

    <div class="form-panel">
   <h3>Hall List</h3>
 <asp:GridView ID="gvHalls" runat="server" AutoGenerateColumns="False"
CssClass="grid-table" AllowPaging="True" PageSize="10"
            OnPageIndexChanging="gvHalls_PageIndexChanging"
       OnRowCommand="gvHalls_RowCommand"
            DataKeyNames="HALL_ID">
     <Columns>
         <asp:BoundField DataField="HALL_ID" HeaderText="ID" ReadOnly="True" />
   <asp:BoundField DataField="HALL_NAME" HeaderText="Name" />
       <asp:BoundField DataField="HALL_CAPACITY" HeaderText="Capacity" />
       <asp:BoundField DataField="HALL_NO" HeaderText="Hall No" />
         <asp:BoundField DataField="HALL_TYPE" HeaderText="Type" />
           <asp:BoundField DataField="THEATRE_NAME" HeaderText="Theatre" />
     <asp:TemplateField HeaderText="">
  <ItemTemplate>
        <asp:LinkButton ID="lnkEditHall" runat="server" CommandName="EditHall" CommandArgument='<%# Eval("HALL_ID") %>' CssClass="btn btn-warning btn-icon" ToolTip="Edit" />
          <asp:LinkButton ID="lnkDeleteHall" runat="server" CommandName="DeleteHall" CommandArgument='<%# Eval("HALL_ID") %>' CssClass="btn btn-danger btn-icon" ToolTip="Delete" OnClientClick="return confirm('Delete this hall?');" />
          </ItemTemplate>
   </asp:TemplateField>
       </Columns>
   <PagerStyle CssClass="pager-row" />
   <EmptyDataTemplate>
          <p style="padding:30px; text-align:center; color:#5a5a6e;">No halls found.</p>
     </EmptyDataTemplate>
     </asp:GridView>
    </div>

</asp:Content>
