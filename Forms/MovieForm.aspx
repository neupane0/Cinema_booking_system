<%@ Page Title="Movie Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieForm.aspx.cs" Inherits="Application_Himal.Forms.MovieForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-header">
     <h2>Movies</h2>
  <p>Manage movie information &mdash; Insert, Update, Delete</p>
    </div>

<asp:Label ID="lblMessage" runat="server" />

    <div class="form-panel">
  <h3><asp:Label ID="lblFormMode" runat="server" Text="Add New Movie" /></h3>
        <asp:HiddenField ID="hfMovieId" runat="server" />
        <div class="form-group">
     <label>Movie Title</label>
 <asp:TextBox ID="txtMovieTitle" runat="server" CssClass="form-control" placeholder="Enter movie title" />
      </div>
  <div class="form-group">
    <label>Genre</label>
       <asp:TextBox ID="txtGenre" runat="server" CssClass="form-control" placeholder="e.g. Action, Comedy, Drama" />
  </div>
    <div class="form-group">
  <label>Release Date</label>
    <asp:TextBox ID="txtReleaseDate" runat="server" CssClass="form-control" TextMode="Date" />
 </div>
      <div class="form-group">
         <label>Rating</label>
       <asp:TextBox ID="txtRating" runat="server" CssClass="form-control" placeholder="e.g. PG, PG-13, R" />
     </div>
        <div class="btn-group">
     <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-info" OnClick="btnCancel_Click" Visible="false" />
   <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-warning" OnClick="btnUpdate_Click" Visible="false" />
     <asp:Button ID="btnInsert" runat="server" Text="&#10010; Insert" CssClass="btn btn-success" OnClick="btnInsert_Click" />
      </div>
  </div>

    <div class="form-panel">
  <h3>Movie List</h3>
        <asp:GridView ID="gvMovies" runat="server" AutoGenerateColumns="False"
   CssClass="grid-table" AllowPaging="True" PageSize="10"
 OnPageIndexChanging="gvMovies_PageIndexChanging"
            OnRowCommand="gvMovies_RowCommand"
      DataKeyNames="MOVIE_ID">
         <Columns>
       <asp:BoundField DataField="MOVIE_ID" HeaderText="ID" ReadOnly="True" />
   <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Title" />
      <asp:BoundField DataField="GENRE" HeaderText="Genre" />
             <asp:BoundField DataField="RELEASE_DATE" HeaderText="Release Date" DataFormatString="{0:dd-MMM-yyyy}" />
    <asp:BoundField DataField="RATING" HeaderText="Rating" />
     <asp:TemplateField HeaderText="">
      <ItemTemplate>
           <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" CommandArgument='<%# Eval("MOVIE_ID") %>' CssClass="btn btn-warning btn-icon" ToolTip="Edit" />
    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("MOVIE_ID") %>' CssClass="btn btn-danger btn-icon" ToolTip="Delete" OnClientClick="return confirm('Are you sure you want to delete this movie?');" />
        </ItemTemplate>
 </asp:TemplateField>
   </Columns>
            <PagerStyle CssClass="pager-row" />
            <EmptyDataTemplate>
 <p style="padding:30px; text-align:center; color:#5a5a6e;">No movies found.</p>
   </EmptyDataTemplate>
        </asp:GridView>
    </div>

</asp:Content>
