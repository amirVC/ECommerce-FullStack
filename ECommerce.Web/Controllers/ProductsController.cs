using ECommerce.Web.DTOs;
using ECommerce.Web.Helpers;
using ECommerce.Web.Interfaces;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly IWishlistService _wishlistService;
    private readonly IAuthService _authService;
    private readonly IReviewService _reviewService;
    private readonly IRecentlyViewedService _recentlyViewedService;
    private readonly ICategoryService _categoryService;

    public ProductsController(
        IProductService productService,
        IWishlistService wishlistService,
        IAuthService authService,
        IReviewService reviewService,
        IRecentlyViewedService recentlyViewedService,
        ICategoryService categoryService)
    {
        _productService = productService;
        _wishlistService = wishlistService;
        _authService = authService;
        _reviewService = reviewService;
        _recentlyViewedService = recentlyViewedService;
        _categoryService = categoryService;
    }

    private bool IsLoggedIn =>
        !string.IsNullOrWhiteSpace(_authService.GetToken());


     
    // PRODUCTS INDEX
    // URL: /Products
     

    public async Task<IActionResult> Index(
        int page = 1,
        string? search = null,
        int? categoryId = null,
        string? sortBy = null)
    {
        return await BuildCatalogPageAsync(
            page,
            search,
            categoryId,
            sortBy);
    }


     
[HttpGet("/categories/{categorySlug}")]
public async Task<IActionResult> CategoryBySlug(
    string categorySlug,
    int page = 1,
    string? search = null,
    string? sortBy = null)
{
    if (string.IsNullOrWhiteSpace(categorySlug))
        return NotFound();

    var categories = await _categoryService.GetAllAsync();

    var category = categories.FirstOrDefault(c =>
        string.Equals(c.Slug, categorySlug,
            StringComparison.OrdinalIgnoreCase));

    if (category == null)
        return NotFound();

    ViewData["Title"] = $"{category.Name} Products";
    ViewData["MetaDescription"] = $"Explore our {category.Name} products.";

    ViewBag.CategorySlug = category.Slug;

    return await BuildCatalogPageAsync(
        page, search, category.Id, sortBy);
}


     
    // SHARED PRODUCT CATALOG
     

    private async Task<IActionResult> BuildCatalogPageAsync(
        int page,
        string? search,
        int? categoryId,
        string? sortBy)
    {
        var result = await _productService.GetProductsAsync(
            page,
            search,
            categoryId,
            sortBy);

        var model = new ProductCatalogViewModel
        {
            Products = result,
            Search = search,
            CategoryId = categoryId,
            SortBy = sortBy,

            WishlistedProductIds = IsLoggedIn
                ? await _wishlistService.GetWishlistedProductIdsAsync()
                : new HashSet<int>()
        };

        return View("Index", model);
    }


     
    // PRODUCT SEO
     

    private void SetProductSeoMetadata(ProductViewModel product)
    {
        ViewData["Title"] = product.Name;
        ViewData["Robots"] = "index, follow";

        var description = product.Description ?? string.Empty;

        description = System.Net.WebUtility.HtmlDecode(
            System.Text.RegularExpressions.Regex.Replace(
                description,
                "<[^>]*>",
                " "));

        description = System.Text.RegularExpressions.Regex.Replace(
            description,
            @"\s+",
            " ").Trim();

        if (string.IsNullOrWhiteSpace(description))
        {
            description = $"Discover {product.Name} in our online store.";
        }

        const int maxDescriptionLength = 160;

        if (description.Length > maxDescriptionLength)
        {
            description = description[..157].TrimEnd() + "...";
        }

        ViewData["MetaDescription"] = description;

        var canonicalUrl = !string.IsNullOrWhiteSpace(product.Slug)
            ? Url.Action(
                nameof(DetailsBySlug),
                "Products",
                new { slug = product.Slug },
                Request.Scheme)
            : Url.Action(
                nameof(Details),
                "Products",
                new { id = product.Id },
                Request.Scheme);

        ViewData["CanonicalUrl"] = canonicalUrl;
    }


     
    // PRODUCT DETAILS BY ID
     

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        if (product == null)
            return NotFound();

        return await BuildDetailsPageAsync(product);
    }


     
    // PRODUCT DETAILS BY SLUG
    // URL: /products/product-slug
     

    [HttpGet("/products/{slug}")]
    public async Task<IActionResult> DetailsBySlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return NotFound();

        var product = await _productService.GetProductBySlugAsync(slug);

        if (product == null)
            return NotFound();

        return await BuildDetailsPageAsync(product);
    }


     
    // SHARED PRODUCT DETAILS PAGE
     

    private async Task<IActionResult> BuildDetailsPageAsync(
        ProductViewModel product)
    {
        var id = product.Id;

        SetProductSeoMetadata(product);

        var reviewsPage = await _reviewService.GetProductReviewsAsync(
            id, page: 1, pageSize: 20);

        var summary = await _reviewService.GetReviewSummaryAsync(id);

        var myReview = IsLoggedIn
            ? await _reviewService.GetMyReviewForProductAsync(id)
            : null;


        // Add to recently viewed

        if (IsLoggedIn)
        {
            try
            {
                await _recentlyViewedService.AddAsync(id);
            }
            catch
            {
            }
        }
        else
        {
            GuestRecentlyViewedHelper.Add(
                HttpContext.Session,
                new RecentlyViewedDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Slug = product.Slug,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    ThumbnailUrl = product.ThumbnailUrl,
                    AverageRating = summary.AverageRating,
                    ReviewCount = summary.TotalReviews,
                    IsOnSale = product.IsOnSale,
                    SalePrice = product.SalePrice,
                    SaleStartDate = product.SaleStartDate,
                    SaleEndDate = product.SaleEndDate,
                    EffectivePrice = product.EffectivePrice,
                    CampaignDiscount = product.CampaignDiscount,
                    HasCampaign = product.HasCampaign,
                    CampaignName = product.CampaignName,
                    FinalPrice = product.FinalPrice,
                    TotalDiscountAmount = product.TotalDiscountAmount
                });
        }


        // Get recently viewed products

        List<RecentlyViewedDto> recentlyViewed;

        if (IsLoggedIn)
        {
            try
            {
                recentlyViewed = await _recentlyViewedService.GetAsync();
            }
            catch
            {
                recentlyViewed = new List<RecentlyViewedDto>();
            }
        }
        else
        {
            recentlyViewed = GuestRecentlyViewedHelper.Get(
                HttpContext.Session);
        }

        recentlyViewed = recentlyViewed
            .Where(x => x.Id != id)
            .Take(4)
            .ToList();


        // Related products

        var related = await _productService.GetRelatedProductsAsync(id);


        // Build product details model

        var model = new ProductDetailsViewModel
        {
            Product = product,
            RelatedProducts = related,
            RecentlyViewed = recentlyViewed,

            ReviewSummary = new ReviewSummaryViewModel
            {
                AverageRating = summary.AverageRating,
                TotalReviews = summary.TotalReviews,
                RatingBreakdown = summary.RatingBreakdown
            },

            Reviews = reviewsPage.Items
                .Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    UserName = r.UserName,
                    Rating = r.Rating,
                    Title = r.Title,
                    Comment = r.Comment,
                    ImageUrl = r.ImageUrl,
                    IsVerifiedPurchase = r.IsVerifiedPurchase,
                    CreatedAt = r.CreatedAt
                })
                .ToList(),

            CanReview = IsLoggedIn && myReview == null,

            MyReview = myReview == null
                ? null
                : new ReviewViewModel
                {
                    Id = myReview.Id,
                    UserName = myReview.UserName,
                    Rating = myReview.Rating,
                    Title = myReview.Title,
                    Comment = myReview.Comment,
                    ImageUrl = myReview.ImageUrl,
                    IsVerifiedPurchase = myReview.IsVerifiedPurchase,
                    CreatedAt = myReview.CreatedAt
                }
        };

        ViewBag.IsWishlisted =
            IsLoggedIn &&
            (await _wishlistService.GetWishlistedProductIdsAsync())
                .Contains(id);

        return View("Details", model);
    }


     
    // SUBMIT REVIEW
     

    [HttpPost]
    public async Task<IActionResult> SubmitReview(
        CreateReviewViewModel model)
    {
        if (!IsLoggedIn)
        {
            return RedirectToAction(
                "Login",
                "Account",
                new
                {
                    returnUrl = Url.Action(
                        "Details",
                        new { id = model.ProductId })
                });
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] =
                "Please check your review and try again.";

            return RedirectToAction(
                "Details",
                new { id = model.ProductId });
        }

        try
        {
            await _reviewService.CreateReviewAsync(
                new CreateReviewDto
                {
                    ProductId = model.ProductId,
                    Rating = model.Rating,
                    Title = model.Title,
                    Comment = model.Comment
                },
                model.Image);

            TempData["Success"] = "Thanks for your review!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(
            "Details",
            new { id = model.ProductId });
    }


     
    // EDIT REVIEW
     

    [HttpPost]
    public async Task<IActionResult> EditReview(
        int reviewId,
        int productId,
        CreateReviewViewModel model)
    {
        if (!IsLoggedIn)
        {
            return RedirectToAction(
                "Login",
                "Account",
                new
                {
                    returnUrl = Url.Action(
                        "Details",
                        new { id = productId })
                });
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] =
                "Please check your review and try again.";

            return RedirectToAction(
                "Details",
                new { id = productId });
        }

        try
        {
            await _reviewService.UpdateReviewAsync(
                reviewId,
                new CreateReviewDto
                {
                    ProductId = productId,
                    Rating = model.Rating,
                    Title = model.Title,
                    Comment = model.Comment
                },
                model.Image);

            TempData["Success"] = "Your review was updated.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(
            "Details",
            new { id = productId });
    }


     
    // DELETE REVIEW
     

    [HttpPost]
    public async Task<IActionResult> DeleteReview(
        int reviewId,
        int productId)
    {
        if (!IsLoggedIn)
        {
            return RedirectToAction(
                "Login",
                "Account",
                new
                {
                    returnUrl = Url.Action(
                        "Details",
                        new { id = productId })
                });
        }

        try
        {
            await _reviewService.DeleteReviewAsync(reviewId);

            TempData["Success"] = "Your review was deleted.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(
            "Details",
            new { id = productId });
    }
}