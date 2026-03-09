<%@ Page Title="Ticket Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TicketForm.aspx.cs" Inherits="Application_Himal.Forms.TicketForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-header">
   <h2>Tickets</h2>
 <p>Manage tickets, bookings, and cancellations &mdash; Insert, Update, Delete</p>
    </div>

    <asp:Label ID="lblMessage" runat="server" />

    <!-- Booking Section -->
    <div class="form-panel">
  <h3><asp:Label ID="lblBookingMode" runat="server" Text="Add New Booking" /></h3>
        <asp:HiddenField ID="hfBookingId" runat="server" />
  <div class="form-group">
     <label>Customer</label>
  <asp:DropDownList ID="ddlCustomer" runat="server" CssClass="form-control" />
        </div>
    <div class="form-group">
   <label>Showtime</label>
<asp:DropDownList ID="ddlShowtime" runat="server" CssClass="form-control" />
        </div>
      <div class="form-group">
     <label>Booking Status</label>
    <asp:DropDownList ID="ddlBookStatus" runat="server" CssClass="form-control">
  <asp:ListItem Text="Confirmed" Value="Confirmed" />
           <asp:ListItem Text="Pending" Value="Pending" />
    <asp:ListItem Text="Cancelled" Value="Cancelled" />
  </asp:DropDownList>
    </div>
    <div class="form-group">
        <label>Booking Date</label>
     <asp:TextBox ID="txtBookDate" runat="server" CssClass="form-control" TextMode="Date" />
        </div>
      <div class="form-group">
  <label>Payment Status</label>
  <asp:DropDownList ID="ddlPayStatus" runat="server" CssClass="form-control">
            <asp:ListItem Text="Paid" Value="Paid" />
 <asp:ListItem Text="Pending" Value="Pending" />
     <asp:ListItem Text="Refunded" Value="Refunded" />
    </asp:DropDownList>
    </div>
        <div class="btn-group">
    <asp:Button ID="btnCancelBooking" runat="server" Text="Cancel" CssClass="btn btn-info" OnClick="btnCancelBookingEdit_Click" Visible="false" />
 <asp:Button ID="btnUpdateBooking" runat="server" Text="Update Booking" CssClass="btn btn-warning" OnClick="btnUpdateBooking_Click" Visible="false" />
  <asp:Button ID="btnInsertBooking" runat="server" Text="&#10010; Insert Booking" CssClass="btn btn-success" OnClick="btnInsertBooking_Click" />
        </div>
    </div>

    <div class="form-panel">
  <h3>Booking List</h3>
     <asp:GridView ID="gvBookings" runat="server" AutoGenerateColumns="False"
     CssClass="grid-table" AllowPaging="True" PageSize="10"
      OnPageIndexChanging="gvBookings_PageIndexChanging"
    OnRowCommand="gvBookings_RowCommand"
    DataKeyNames="BOOKING_ID">
      <Columns>
  <asp:BoundField DataField="BOOKING_ID" HeaderText="ID" />
   <asp:BoundField DataField="CUST_NAME" HeaderText="Customer" />
    <asp:BoundField DataField="SHOW_DISPLAY" HeaderText="Showtime" />
      <asp:BoundField DataField="BOOK_STATUS" HeaderText="Status" />
      <asp:BoundField DataField="BOOK_DATE" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
     <asp:BoundField DataField="PAY_STATUS" HeaderText="Payment" />
    <asp:TemplateField HeaderText="">
       <ItemTemplate>
      <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" CommandArgument='<%# Eval("BOOKING_ID") %>' CssClass="btn btn-warning btn-icon" ToolTip="Edit" />
        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("BOOKING_ID") %>' CssClass="btn btn-danger btn-icon" ToolTip="Delete" OnClientClick="return confirm('Delete this booking?');" />
    </ItemTemplate>
    </asp:TemplateField>
     </Columns>
     <PagerStyle CssClass="pager-row" />
          <EmptyDataTemplate>
    <p style="padding:30px; text-align:center; color:#5a5a6e;">No bookings found.</p>
  </EmptyDataTemplate>
        </asp:GridView>
    </div>

    <hr class="section-divider" />

    <!-- Ticket Section -->
    <div class="form-panel">
  <h3><asp:Label ID="lblTicketMode" runat="server" Text="Add New Ticket" /></h3>
     <asp:HiddenField ID="hfTicketId" runat="server" />
   <div class="form-group">
 <label>Ticket Number</label>
   <asp:TextBox ID="txtTicketNo" runat="server" CssClass="form-control" placeholder="e.g. TKT-001" />
   </div>
     <div class="form-group">
 <label>Ticket Status</label>
      <asp:DropDownList ID="ddlTicketStatus" runat="server" CssClass="form-control">
      <asp:ListItem Text="Active" Value="Active" />
     <asp:ListItem Text="Used" Value="Used" />
 <asp:ListItem Text="Cancelled" Value="Cancelled" />
   </asp:DropDownList>
      </div>
     <div class="form-group">
      <label>Seat</label>
     <asp:DropDownList ID="ddlSeat" runat="server" CssClass="form-control" />
     </div>
   <div class="form-group">
    <label>Pricing</label>
        <asp:DropDownList ID="ddlPricing" runat="server" CssClass="form-control" />
        </div>
     <div class="form-group">
      <label>Booking</label>
 <asp:DropDownList ID="ddlBooking" runat="server" CssClass="form-control" />
  </div>
   <div class="btn-group">
   <asp:Button ID="btnCancelTicket" runat="server" Text="Cancel" CssClass="btn btn-info" OnClick="btnCancelTicketEdit_Click" Visible="false" />
  <asp:Button ID="btnUpdateTicket" runat="server" Text="Update Ticket" CssClass="btn btn-warning" OnClick="btnUpdateTicket_Click" Visible="false" />
<asp:Button ID="btnInsertTicket" runat="server" Text="&#10010; Insert Ticket" CssClass="btn btn-success" OnClick="btnInsertTicket_Click" />
        </div>
    </div>

    <div class="form-panel">
   <h3>Ticket List</h3>
  <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="False"
   CssClass="grid-table" AllowPaging="True" PageSize="10"
    OnPageIndexChanging="gvTickets_PageIndexChanging"
  OnRowCommand="gvTickets_RowCommand"
   DataKeyNames="TICKET_ID">
  <Columns>
       <asp:BoundField DataField="TICKET_ID" HeaderText="ID" />
    <asp:BoundField DataField="TICKET_NO" HeaderText="Ticket No" />
   <asp:BoundField DataField="TICKET_STATUS" HeaderText="Status" />
    <asp:BoundField DataField="SEAT_DISPLAY" HeaderText="Seat" />
       <asp:BoundField DataField="BASE_PRICE" HeaderText="Price" DataFormatString="{0:C}" />
    <asp:BoundField DataField="BOOKING_ID" HeaderText="Booking" />
    <asp:TemplateField HeaderText="">
    <ItemTemplate>
  <asp:LinkButton ID="lnkEditT" runat="server" CommandName="EditTicket" CommandArgument='<%# Eval("TICKET_ID") %>' CssClass="btn btn-warning btn-icon" ToolTip="Edit" />
    <asp:LinkButton ID="lnkDeleteT" runat="server" CommandName="DeleteTicket" CommandArgument='<%# Eval("TICKET_ID") %>' CssClass="btn btn-danger btn-icon" ToolTip="Delete" OnClientClick="return confirm('Delete this ticket?');" />
    </ItemTemplate>
    </asp:TemplateField>
 </Columns>
  <PagerStyle CssClass="pager-row" />
   <EmptyDataTemplate>
     <p style="padding:30px; text-align:center; color:#5a5a6e;">No tickets found.</p>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>

</asp:Content>
