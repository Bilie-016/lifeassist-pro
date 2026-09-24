<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="Shop.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.Shop" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        function filterProducts(category) {
            const products = document.querySelectorAll('.product');
            products.forEach((product) => {
                if (category === 'all' || product.dataset.category === category) {
                    product.style.display = ''; 
                } else {
                    product.style.display = 'none'; 
                }
            });
        }
    </script>
 <style>
    h1.h2{
    font-family: 'Montserrat', sans-serif;
    font-weight: 700;
}

.category-title {
    font-family: 'Lora', serif;
    font-weight: 600;
    color: darkgreen;
    margin-bottom: 15px;
    transition: color 0.3s ease;
}

.category-title:hover {
    color: green;
}

.category-link {
    font-family: 'Roboto', sans-serif;
    font-size: 1.1rem;
    color: #666;
    padding: 5px 0;
    display: inline-block;
    text-decoration: none;
    transition: color 0.3s ease, text-shadow 0.3s ease;
}

.category-link:hover {
    color: #007bff;
    text-shadow: 1px 1px 10px rgba(0, 123, 255, 0.5);
}

ul.templatemo-accordion {
    border-left: 2px solid black;
    padding-left: 15px;
}

li.pb-4 {
    border-bottom: 1px solid #ddd;
    padding-bottom: 15px;
}
</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Start Content -->
    <div class="container py-5">
        <div class="row">
            <!-- Sidebar for Categories -->
            <div class="col-lg-3">
    <h1 class="h2 pb-4" style="color:black">Categories</h1>
    <ul class="list-unstyled templatemo-accordion">
        <li class="pb-4">
            <label class="d-flex justify-content-between h3 text-decoration-none category-title">Hearing Aids</label>
            <a href="javascript:void(0);" class="category-link" onclick="filterProducts('BTE')">Behind The Ear</a><br />
            <a href="javascript:void(0);" class="category-link" onclick="filterProducts('ITE')">In The Ear</a><br />
            <a href="javascript:void(0);" class="category-link" onclick="filterProducts('RITE')">Receiver In The Ear</a><br />
        </li>
        <li class="pb-4">
            <label class="d-flex justify-content-between h3 text-decoration-none category-title">Wheelchairs</label>
            <a href="javascript:void(0);" class="category-link" onclick="filterProducts('MW')">Manual Wheelchair</a><br />
            <a href="javascript:void(0);" class="category-link" onclick="filterProducts('PW')">Powered Wheelchair</a><br />
        </li>
        <li class="pb-4">
            <label class="d-flex justify-content-between h3 text-decoration-none category-title">Walking Aids</label>
            <a href="javascript:void(0);" class="category-link" onclick="filterProducts('Crutches')">Crutches</a><br />
            <a href="javascript:void(0);" class="category-link" onclick="filterProducts('Walker')">Walkers</a><br />
        </li>
        <li class="pb-4">
            <label class="d-flex justify-content-between h3 text-decoration-none category-title">Vision Aids</label>
            <a href="javascript:void(0);" class="category-link" onclick="filterProducts('Magnifiers')">Magnifiers</a><br />
            <a href="javascript:void(0);" class="category-link" onclick="filterProducts('Specs')">Specs</a><br />
        </li>
    </ul>
</div>


            <!-- Main Content Area -->
            <div class="col-lg-9">
                <!-- Display Filtered Products -->
                <div id="AllDisplay" class="row" runat="server">
                    
                    
                </div>
                <br />
                <h1><strong><span style="color:green">YOUR </span></strong>WISHLIST</h1>
                <div id="WishlistProducts" class="row" runat="server">
                    
                    
                </div>
        </div>
    <!-- End Content -->
 </div>
</asp:Content>
