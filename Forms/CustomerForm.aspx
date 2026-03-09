<%@ Page Title="Customer Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CustomerForm.aspx.cs" Inherits="Application_Himal.Forms.CustomerForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-header">
        <h2>Customers</h2>
        <p>Manage customer information &mdash; Insert, Update, Delete</p>
    </div>

    <asp:Label ID="lblMessage" runat="server" />

    <!-- Insert / Edit Form -->
    <div class="form-panel">
  <h3><asp:Label ID="lblFormMode" runat="server" Text="Add New Customer" /></h3>
        <asp:HiddenField ID="hfCustId" runat="server" />
        <div class="form-group">
   <label>Customer Name</label>
            <asp:TextBox ID="txtCustName" runat="server" CssClass="form-control" placeholder="Enter customer name" />
        </div>
   <div class="form-group">
        <label>Phone</label>
  <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="Enter phone number" />
        </div>
        <div class="form-group">
            <label>Email</label>
    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter email address" />
        </div>
        <div class="form-group">
 <label>Join Date</label>
   <asp:TextBox ID="txtJoinDate" runat="server" CssClass="form-control" TextMode="Date" />
        </div>
        <div class="btn-group">
       <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-info" OnClick="btnCancel_Click" Visible="false" />
  <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-warning" OnClick="btnUpdate_Click" Visible="false" />
      <asp:Button ID="btnInsert" runat="server" Text="&#10010; Insert" CssClass="btn btn-success" OnClick="btnInsert_Click" />
        </div>
    </div>

    <!-- Customer Grid -->
    <div class="form-panel">
        <h3>Customer List</h3>
        <asp:GridView ID="gvCustomers" runat="server" AutoGenerateColumns="False"
   CssClass="grid-table" AllowPaging="True" PageSize="10"
            OnPageIndexChanging="gvCustomers_PageIndexChanging"
            OnRowCommand="gvCustomers_RowCommand"
            DataKeyNames="CUST_ID">
      <Columns>
    <asp:BoundField DataField="CUST_ID" HeaderText="ID" ReadOnly="True" />
             <asp:BoundField DataField="CUST_NAME" HeaderText="Name" />
                <asp:BoundField DataField="PHONE" HeaderText="Phone" />
        <asp:BoundField DataField="EMAIL" HeaderText="Email" />
    <asp:BoundField DataField="JOIN_DATE" HeaderText="Join Date" DataFormatString="{0:dd-MMM-yyyy}" />
        <asp:TemplateField HeaderText="">
                <ItemTemplate>
           <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" CommandArgument='<%# Eval("CUST_ID") %>' CssClass="btn btn-warning btn-icon" ToolTip="Edit" />
           <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("CUST_ID") %>' CssClass="btn btn-danger btn-icon" ToolTip="Delete" OnClientClick="return confirm('Are you sure you want to delete this customer?');" />
                 </ItemTemplate>
    </asp:TemplateField>
     </Columns>
          <PagerStyle CssClass="pager-row" />
            <EmptyDataTemplate>
          <p style="padding:30px; text-align:center; color:#5a5a6e;">No customers found.</p>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>

</asp:Content>
