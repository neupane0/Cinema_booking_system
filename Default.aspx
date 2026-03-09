<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Application_Himal.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Hero Section -->
  <div class="dashboard-hero">
        <h1><span>CinemaOS</span> Dashboard</h1>
  <p>Manage movies, theaters, showtimes, and ticket bookings all in one place</p>
    </div>

    <!-- Basic CRUD Forms Section -->
    <h2 class="section-title">Management</h2>
    <div class="dashboard-grid">
        <a href="<%= ResolveUrl("~/Forms/CustomerForm.aspx") %>" class="dashboard-card">
  <div class="card-icon">&#9823;</div>
          <h3>Customers</h3>
            <p>Add, edit, and manage customer information</p>
        </a>

        <a href="<%= ResolveUrl("~/Forms/MovieForm.aspx") %>" class="dashboard-card">
            <div class="card-icon">&#9654;</div>
          <h3>Movies</h3>
          <p>Manage movie titles, genres, and ratings</p>
        </a>

   <a href="<%= ResolveUrl("~/Forms/TheatreHallForm.aspx") %>" class="dashboard-card">
    <div class="card-icon">&#9960;</div>
       <h3>Theatres &amp; Halls</h3>
       <p>Manage theatres and their screening halls</p>
        </a>

        <a href="<%= ResolveUrl("~/Forms/ShowtimeForm.aspx") %>" class="dashboard-card">
            <div class="card-icon">&#9201;</div>
   <h3>Showtimes</h3>
            <p>Schedule movie showtimes in halls</p>
      </a>

        <a href="<%= ResolveUrl("~/Forms/TicketForm.aspx") %>" class="dashboard-card">
            <div class="card-icon">&#9903;</div>
            <h3>Tickets</h3>
            <p>Manage ticket bookings and payments</p>
 </a>
    </div>

    <!-- Complex Query Forms Section -->
    <h2 class="section-title">Analytics &amp; Reports</h2>
 <div class="dashboard-grid">
        <a href="<%= ResolveUrl("~/Forms/UserTicketForm.aspx") %>" class="dashboard-card">
  <div class="card-icon">&#9998;</div>
     <h3>User Ticket History</h3>
            <p>View customer details with tickets bought in the last 6 months</p>
     </a>

        <a href="<%= ResolveUrl("~/Forms/TheatreMovieForm.aspx") %>" class="dashboard-card">
         <div class="card-icon">&#9782;</div>
            <h3>Theatre Schedule</h3>
            <p>Browse movies and showtimes for a selected theatre</p>
   </a>

        <a href="<%= ResolveUrl("~/Forms/OccupancyForm.aspx") %>" class="dashboard-card">
            <div class="card-icon">&#9650;</div>
 <h3>Occupancy Report</h3>
            <p>Top 3 theatres with highest seat occupancy per movie</p>
        </a>
    </div>

</asp:Content>
