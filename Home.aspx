<%@ Page Title="" Language="C#" MasterPageFile="~/LifeAssist.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="SBSM_GRP_PRJ_WEB.Home" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Start Banner Hero -->
    <div id="template-mo-zay-hero-carousel" class="carousel slide" data-bs-ride="carousel">
        <ol class="carousel-indicators">
            <li data-bs-target="#template-mo-zay-hero-carousel" data-bs-slide-to="0" class="active"></li>
            <li data-bs-target="#template-mo-zay-hero-carousel" data-bs-slide-to="1"></li>
            <li data-bs-target="#template-mo-zay-hero-carousel" data-bs-slide-to="2"></li>
        </ol>
        <div class="carousel-inner">
            <div class="carousel-item active">
                <div class="container">
                    <div class="row p-5">
                        <div class="mx-auto col-md-8 col-lg-6 order-lg-last">
                            <img class="img-fluid" src="https://www.karmamedical.com/wp-content/uploads/2018/08/Ergo-Lite2-S-1050x960-1008.png" alt="">
                        </div>
                        <div class="col-lg-6 mb-0 d-flex align-items-center">
                            <div class="text-align-left align-self-center">
                                <h1 class="h1 text-success"><b>LifeAssist</b>Pro</h1>
                                <p>
 Welcome to LifeAssist Pro, where innovation meets accessibility. We are dedicated to empowering individuals with disabilities by offering a range of cutting-edge assistive devices designed to enhance independence 
 and improve quality of life. Our commitment is to transform challenges into opportunities, providing smart
 solutions that meet your unique needs. At LifeAssist Pro, we believe that everyone deserves to live
 life on their own terms, and we're here to support that journey with the latest in assistive technology.
 Explore our offerings and discover how we can help you redefine what's possible.
                                </p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="carousel-item">
                <div class="container">
                    <div class="row p-5">
                        <div class="mx-auto col-md-8 col-lg-6 order-lg-last">
                            <img class="img-fluid" src="https://pnghq.com/wp-content/uploads/hearing-aids-styles-gippsland-18807.png" alt="">
                        </div>
                        <div class="col-lg-6 mb-0 d-flex align-items-center">
                            <div class="text-align-left">
                                <p>
                                   Unlock greater freedom with us.
								   Our advanced assistive devices are crafted to boost independence and enrich your daily life. 
								   Explore our solutions and embrace a new level of empowerment
                                </p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="carousel-item">
                <div class="container">
                    <div class="row p-5">
                        <div class="mx-auto col-md-8 col-lg-6 order-lg-last">
                            <img class="img-fluid" src="https://th.bing.com/th/id/R.520eaacd224c51fa159709ea3c6a4d74?rik=1KQqryyChCiJzA&riu=http%3a%2f%2fwww.vuzix.com%2fcdn%2fshop%2fproducts%2fProduct_Image_Product_Image_M100_high_frame_3_sm_20161108172026246_20180103220704388.png%3fv%3d1633399782&ehk=6jmCPvKERALNl8hTxaVUqxtl%2bt4UjXhVKkK3ZYH5WGQ%3d&risl=&pid=ImgRaw&r=0" alt="">
                        </div>
                        <div class="col-lg-6 mb-0 d-flex align-items-center">
                            <div class="text-align-left">
                                <p>
                                    With a focus on cutting-edge solutions and personalized support, we aim to transform everyday challenges into opportunities for greater freedom and ease. Whether you’re seeking to improve 
									mobility, communication, or daily functionality, our diverse range of products is designed to meet your unique
									needs and exceed your expectations.
									Explore our offerings and see how we can help you achieve a more empowered and fulfilling life.
                                </p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <a class="carousel-control-prev text-decoration-none w-auto ps-3" href="#template-mo-zay-hero-carousel" role="button" data-bs-slide="prev">
            <i class="fas fa-chevron-left"></i>
        </a>
        <a class="carousel-control-next text-decoration-none w-auto pe-3" href="#template-mo-zay-hero-carousel" role="button" data-bs-slide="next">
            <i class="fas fa-chevron-right"></i>
        </a>
    </div>
    <!-- End Banner Hero -->


    <!-- Start Categories of The Month -->
    <section class="container py-5">
        <div class="row text-center pt-3">
            <div class="col-lg-6 m-auto">
                <h1 class="h1">Categories of The Month</h1>
            </div>
        </div>
        <div class="row">
            <div class="col-12 col-md-4 p-5 mt-3">
                <a href="#"><img src="https://static.timesofisrael.com/www/uploads/2018/10/OrCam153-640x400.jpg" class="rounded-circle img-fluid border"></a>
                <h5 class="text-center mt-3 mb-3">Vision Aids</h5>
                <p class="text-center"><a href="Shop.aspx" class="btn btn-success">Go Shop</a></p>
            </div>
            <div class="col-12 col-md-4 p-5 mt-3">
                <a href="#"><img src="https://th.bing.com/th/id/OIP.gdjGSAi7-RLcrb5JI1dovwAAAA?rs=1&pid=ImgDetMain" class="rounded-circle img-fluid border"></a>
                <h2 class="h5 text-center mt-3 mb-3">Hearing Aids</h2>
                <p class="text-center"><a href="Shop.aspx" class="btn btn-success">Go Shop</a></p>
            </div>
            <div class="col-12 col-md-4 p-5 mt-3">
                <a href="#"><img src="https://th.bing.com/th/id/R.695d34a2e7de5d7c8b4d6ec8d73ecee9?rik=MBfUa6DTimQGhQ&pid=ImgRaw&r=0" class="rounded-circle img-fluid border"></a>
                <h2 class="h5 text-center mt-3 mb-3">Kitchen Aids</h2>
                <p class="text-center"><a href="Shop.aspx" class="btn btn-success">Go Shop</a></p>
            </div>
        </div>
    </section>
    <!-- End Categories of The Month -->


    <!-- Start Featured Product -->
    <section class="bg-light">
        <div class="container py-5">
            <div class="row text-center py-3">
                <div class="col-lg-6 m-auto">
                    <h1 class="h1">Featured Products</h1>
                    <p>
                        Explore our curated selection of top-of-the-line assistive devices, carefully chosen for their innovation, 
						reliability, and impact.
                    </p>
                </div>
            </div>
            <div class="row">
                <div class="col-12 col-md-4 mb-4">
                    <div class="card h-100">
                        <a href="SingleProduct.aspx?ID=11">
                            <img src="Electric_wheelchair_OrangeExplorer.jpg" class="card-img-top" alt="...">
                        </a>
                        <div class="card-body">
                            <ul class="list-unstyled d-flex justify-content-between">
                                <li>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-muted fa fa-star"></i>
                                </li>
                                <li class="text-muted text-right">R23000.00</li>
                            </ul>
                            <a href="SingleProduct.aspx?ID=11" class="h2 text-decoration-none text-dark">Electric Wheelchair Orange Explorer</a>
                            <p class="card-text">
                                The Electric Wheelchair Orange Explorer is a robust and stylish mobility solution designed for comfort and independence
                            </p>
                            <p class="text-muted">Reviews (24)</p>
                        </div>
                    </div>
                </div>
                <div class="col-12 col-md-4 mb-4">
                    <div class="card h-100">
                        <a href="SingleProduct.aspx?ID=22">
                            <img src="M1Glasses.jpeg" class="card-img-top" alt="...">
                        </a>
                        <div class="card-body">
                            <ul class="list-unstyled d-flex justify-content-between">
                                <li>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-muted fa fa-star"></i>
                                </li>
                                <li class="text-muted text-right">R550.00</li>
                            </ul>
                            <a href="SingleProduct.aspx?ID=22" class="h2 text-decoration-none text-dark">Premium Magnifier</a>
                            <p class="card-text">
                                High-quality optical magnifier designed to enhance visual clarity and ease of use for various tasks.
                            </p>
                            <p class="text-muted">Reviews (48)</p>
                        </div>
                    </div>
                </div>
                <div class="col-12 col-md-4 mb-4">
                    <div class="card h-100">
                        <a href="SingleProduct.aspx?ID=20">
                            <img src="WalkerKidsNimboMediumRed.jpg" class="card-img-top" alt="...">
                        </a>
                        <div class="card-body">
                            <ul class="list-unstyled d-flex justify-content-between">
                                <li>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-warning fa fa-star"></i>
                                    <i class="text-warning fa fa-star"></i>
                                </li>
                                <li class="text-muted text-right">R1500.00</li>
                            </ul>
                            <a href="SingleProduct.aspx?ID=20" class="h2 text-decoration-none text-dark">Walker Kids Nimbo Medium</a>
                            <p class="card-text">
                                The Walker Kids Nimbo Medium is a lightweight, height-adjustable pediatric walker designed to provide stability and support for children with mobility challenges
                            </p>
                            <p class="text-muted">Reviews (74)</p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!-- End Featured Product -->
</asp:Content>
