<%@ Page Title="User Ticket History" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserTicketForm.aspx.cs" Inherits="Application_Himal.Forms.UserTicketForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-header">
   <h2>User Ticket History</h2>
        <p>View customer details and all tickets bought in the last 6 months</p>
    </div>

    <div class="filter-panel">
        <label>Select Customer:</label>
   <asp:DropDownList ID="ddlCustomer" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCustomer_SelectedIndexChanged" />
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
    </div>

    <asp:Panel ID="pnlCustomerInfo" runat="server" Visible="false">
        <div class="info-card">
      <h4>Customer Information</h4>
            <div class="info-row">
       <div class="info-item">
          <label>Customer ID</label>
   <span><asp:Label ID="lblCustId" runat="server" /></span>
      </div>
                <div class="info-item">
                <label>Name</label>
              <span><asp:Label ID="lblCustName" runat="server" /></span>
   </div>
           <div class="info-item">
     <label>Phone</label>
       <span><asp:Label ID="lblPhone" runat="server" /></span>
          </div>
 <div class="info-item">
          <label>Email</label>
         <span><asp:Label ID="lblEmail" runat="server" /></span>
     </div>
    <div class="info-item">
      <label>Join Date</label>
             <span><asp:Label ID="lblJoinDate" runat="server" /></span>
          </div>
     </div>
  </div>
    </asp:Panel>

    <asp:Panel ID="pnlTickets" runat="server" Visible="false">
        <div class="form-panel">
         <h3>Tickets Purchased (Last 6 Months)</h3>
            <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="False"
     CssClass="grid-table" AllowPaging="True" PageSize="10"
        OnPageIndexChanging="gvTickets_PageIndexChanging">
  <Columns>
       <asp:BoundField DataField="TICKET_NO" HeaderText="Ticket No" />
          <asp:BoundField DataField="TICKET_STATUS" HeaderText="Status" />
        <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" />
      <asp:BoundField DataField="SHOW_DATE" HeaderText="Show Date" DataFormatString="{0:dd-MMM-yyyy}" />
     <asp:BoundField DataField="SHOW_TIME" HeaderText="Time" />
       <asp:BoundField DataField="THEATRE_NAME" HeaderText="Theatre" />
 <asp:BoundField DataField="HALL_NAME" HeaderText="Hall" />
   <asp:BoundField DataField="SEAT_DISPLAY" HeaderText="Seat" />
  <asp:BoundField DataField="BASE_PRICE" HeaderText="Price" DataFormatString="{0:C}" />
        <asp:BoundField DataField="BOOK_DATE" HeaderText="Booked" DataFormatString="{0:dd-MMM-yyyy}" />
    <asp:BoundField DataField="PAY_STATUS" HeaderText="Payment" />
       </Columns>
       <PagerStyle CssClass="pager-row" />
                <EmptyDataTemplate>
    <p style="padding:30px; text-align:center; color:#5a5a6e;">No tickets found for this customer in the last 6 months.</p>
      </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </asp:Panel>

</asp:Content>
