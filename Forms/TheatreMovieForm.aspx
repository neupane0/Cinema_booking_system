<%@ Page Title="Theatre Movie Schedule" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheatreMovieForm.aspx.cs" Inherits="Application_Himal.Forms.TheatreMovieForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-header">
        <h2>Theatre Schedule</h2>
        <p>View movies and showtimes for a selected theatre</p>
    </div>

    <div class="filter-panel">
        <label>Select Theatre:</label>
        <asp:DropDownList ID="ddlTheatre" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlTheatre_SelectedIndexChanged" />
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
    </div>

    <asp:Panel ID="pnlTheatreInfo" runat="server" Visible="false">
        <div class="info-card">
            <h4>Theatre Information</h4>
            <div class="info-row">
                <div class="info-item">
                    <label>Theatre Name</label>
                    <span><asp:Label ID="lblTheatreName" runat="server" /></span>
                </div>
                <div class="info-item">
                    <label>Location</label>
                    <span><asp:Label ID="lblLocation" runat="server" /></span>
                </div>
                <div class="info-item">
                    <label>Email</label>
                    <span><asp:Label ID="lblTheatreEmail" runat="server" /></span>
                </div>
                <div class="info-item">
                    <label>Total Halls</label>
                    <span><asp:Label ID="lblTotalHalls" runat="server" /></span>
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlSchedule" runat="server" Visible="false">
        <div class="form-panel">
            <h3>Movies &amp; Showtimes</h3>
            <asp:GridView ID="gvSchedule" runat="server" AutoGenerateColumns="False"
                CssClass="grid-table" AllowPaging="True" PageSize="15"
                OnPageIndexChanging="gvSchedule_PageIndexChanging">
                <Columns>
                    <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" />
                    <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                    <asp:BoundField DataField="RATING" HeaderText="Rating" />
                    <asp:BoundField DataField="HALL_NAME" HeaderText="Hall" />
                    <asp:BoundField DataField="HALL_TYPE" HeaderText="Type" />
                    <asp:BoundField DataField="SHOW_DATE" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                    <asp:BoundField DataField="SHOW_TIME" HeaderText="Time" />
                    <asp:BoundField DataField="SHOW_TYPE" HeaderText="Show Type" />
                    <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                </Columns>
                <PagerStyle CssClass="pager-row" />
                <EmptyDataTemplate>
                    <p style="padding:30px; text-align:center; color:#5a5a6e;">No movies scheduled for this theatre.</p>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </asp:Panel>

</asp:Content>
