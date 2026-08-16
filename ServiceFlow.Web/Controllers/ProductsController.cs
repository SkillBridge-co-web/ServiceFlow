using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Web.ViewModels.Products;

namespace ServiceFlow.Web.Controllers
{
    [Authorize(Roles = "Admin,Sales")]
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(
            IProductService productService,
            ICategoryService categoryService,
            IWebHostEnvironment environment)
        {
            _productService = productService;
            _categoryService = categoryService;
            _environment = environment;
        }

        // ============================================================
        // INDEX
        // ============================================================

        public async Task<IActionResult> Index(
            string? search,
            int? categoryId,
            string? sortBy,
            bool descending = false,
            int pageNumber = 1,
            int pageSize = 10)
        {
            sortBy ??= "name";

            PagedResult<ProductDto> products =
                await _productService.GetPagedAsync(
                    search,
                    categoryId,
                    sortBy,
                    descending,
                    pageNumber,
                    pageSize);

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.SortBy = sortBy;
            ViewBag.Descending = descending;

            ViewBag.Categories =
                new SelectList(
                    await _categoryService.GetAllAsync(),
                    "Id",
                    "Name",
                    categoryId);

            return View(products);
        }

        // ============================================================
        // DETAILS
        // ============================================================

        public async Task<IActionResult> Details(
            int id)
        {
            ProductDto? product =
                await _productService.GetByIdAsync(id);

            if (product is null)
            {
                return NotFound();
            }

            return View(product);
        }

        // ============================================================
        // CREATE - GET
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ProductFormViewModel model =
                new();

            await LoadDropdownsAsync(model);

            return View(model);
        }

        // ============================================================
        // CREATE - POST
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ProductFormViewModel model)
        {
            if (await _productService
                .SerialNumberExistsAsync(
                    model.Product.SerialNumber))
            {
                ModelState.AddModelError(
                    "Product.SerialNumber",
                    "A product with this serial number already exists.");
            }

            await ValidateCategoryAsync(
                model.Product);

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model);

                return View(model);
            }

            try
            {
                if (model.ImageFile is not null &&
                    model.ImageFile.Length > 0)
                {
                    model.Product.ImagePath =
                        await SaveProductImageAsync(
                            model.ImageFile);
                }

                await _productService.CreateAsync(
                    model.Product);

                TempData["SuccessMessage"] =
                    "Product created successfully.";

                return RedirectToAction(
                    nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(
                    nameof(model.ImageFile),
                    ex.Message);

                await LoadDropdownsAsync(model);

                return View(model);
            }
        }

        // ============================================================
        // EDIT - GET
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(
            int id)
        {
            ProductDto? product =
                await _productService.GetByIdAsync(
                    id);

            if (product is null)
            {
                return NotFound();
            }

            ProductFormViewModel model =
                new()
                {
                    Product = product
                };

            await LoadDropdownsAsync(model);

            return View(model);
        }

        // ============================================================
        // EDIT - POST
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ProductFormViewModel model)
        {
            if (id != model.Product.Id)
            {
                return BadRequest();
            }

            ProductDto? existingProduct =
                await _productService.GetByIdAsync(
                    id);

            if (existingProduct is null)
            {
                return NotFound();
            }

            if (await _productService
                .SerialNumberExistsAsync(
                    model.Product.SerialNumber,
                    model.Product.Id))
            {
                ModelState.AddModelError(
                    "Product.SerialNumber",
                    "A product with this serial number already exists.");
            }

            await ValidateCategoryAsync(
                model.Product);

            if (!ModelState.IsValid)
            {
                model.Product.ImagePath =
                    existingProduct.ImagePath;

                await LoadDropdownsAsync(model);

                return View(model);
            }

            string? newlySavedImage =
                null;

            try
            {
                model.Product.ImagePath =
                    existingProduct.ImagePath;

                if (model.ImageFile is not null &&
                    model.ImageFile.Length > 0)
                {
                    newlySavedImage =
                        await SaveProductImageAsync(
                            model.ImageFile);

                    model.Product.ImagePath =
                        newlySavedImage;
                }

                bool updated =
                    await _productService.UpdateAsync(
                        model.Product);

                if (!updated)
                {
                    if (!string.IsNullOrWhiteSpace(
                        newlySavedImage))
                    {
                        DeleteProductImage(
                            newlySavedImage);
                    }

                    return NotFound();
                }

                if (!string.IsNullOrWhiteSpace(
                        newlySavedImage) &&
                    !string.IsNullOrWhiteSpace(
                        existingProduct.ImagePath))
                {
                    DeleteProductImage(
                        existingProduct.ImagePath);
                }

                TempData["SuccessMessage"] =
                    "Product updated successfully.";

                return RedirectToAction(
                    nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                if (!string.IsNullOrWhiteSpace(
                    newlySavedImage))
                {
                    DeleteProductImage(
                        newlySavedImage);
                }

                model.Product.ImagePath =
                    existingProduct.ImagePath;

                ModelState.AddModelError(
                    nameof(model.ImageFile),
                    ex.Message);

                await LoadDropdownsAsync(model);

                return View(model);
            }
        }

        // ============================================================
        // DELETE - GET
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(
            int id)
        {
            ProductDto? product =
                await _productService.GetByIdAsync(
                    id);

            if (product is null)
            {
                return NotFound();
            }

            return View(product);
        }

        // ============================================================
        // DELETE - POST
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>
            DeleteConfirmed(
                int id)
        {
            ProductDto? product =
                await _productService.GetByIdAsync(
                    id);

            if (product is null)
            {
                return NotFound();
            }

            bool deleted =
                await _productService.DeleteAsync(
                    id);

            if (!deleted)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(
                product.ImagePath))
            {
                DeleteProductImage(
                    product.ImagePath);
            }

            TempData["SuccessMessage"] =
                "Product deleted successfully.";

            return RedirectToAction(
                nameof(Index));
        }

        // ============================================================
        // VALIDATE CATEGORY
        // ============================================================

        private async Task ValidateCategoryAsync(
            ProductDto product)
        {
            if (product.CategoryId <= 0)
            {
                return;
            }

            CategoryDto? category =
                await _categoryService.GetByIdAsync(
                    product.CategoryId);

            if (category is null)
            {
                ModelState.AddModelError(
                    "Product.CategoryId",
                    "The selected category does not exist.");
            }
        }

        // ============================================================
        // LOAD CATEGORY DROPDOWN
        // ============================================================

        private async Task LoadDropdownsAsync(
            ProductFormViewModel model)
        {
            List<CategoryDto> categories =
                await _categoryService
                    .GetAllAsync();

            model.Categories =
                categories
                    .Select(category =>
                        new SelectListItem
                        {
                            Value =
                                category.Id.ToString(),

                            Text =
                                category.Name,

                            Selected =
                                category.Id ==
                                model.Product.CategoryId
                        })
                    .ToList();
        }

        // ============================================================
        // SAVE PRODUCT IMAGE
        // ============================================================

        private async Task<string?>
            SaveProductImageAsync(
                IFormFile? imageFile)
        {
            if (imageFile is null ||
                imageFile.Length == 0)
            {
                return null;
            }

            string[] allowedExtensions =
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

            string extension =
                Path.GetExtension(
                    imageFile.FileName)
                    .ToLowerInvariant();

            if (!allowedExtensions.Contains(
                extension))
            {
                throw new InvalidOperationException(
                    "Only JPG, JPEG, PNG and WEBP images are allowed.");
            }

            const long maxFileSize =
                5 * 1024 * 1024;

            if (imageFile.Length >
                maxFileSize)
            {
                throw new InvalidOperationException(
                    "The image must be 5 MB or smaller.");
            }

            string[] allowedContentTypes =
            {
                "image/jpeg",
                "image/png",
                "image/webp"
            };

            if (!allowedContentTypes.Contains(
                imageFile.ContentType
                    .ToLowerInvariant()))
            {
                throw new InvalidOperationException(
                    "The uploaded file must be a valid JPG, PNG or WEBP image.");
            }

            string uploadsFolder =
                Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "products");

            Directory.CreateDirectory(
                uploadsFolder);

            string fileName =
                $"{Guid.NewGuid()}{extension}";

            string fullPath =
                Path.Combine(
                    uploadsFolder,
                    fileName);

            await using FileStream stream =
                new(
                    fullPath,
                    FileMode.Create);

            await imageFile.CopyToAsync(
                stream);

            return
                $"/uploads/products/{fileName}";
        }

        // ============================================================
        // DELETE IMAGE FILE
        // ============================================================

        private void DeleteProductImage(
            string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(
                imagePath))
            {
                return;
            }

            string relativePath =
                imagePath
                    .TrimStart('/')
                    .Replace(
                        '/',
                        Path.DirectorySeparatorChar);

            string fullPath =
                Path.Combine(
                    _environment.WebRootPath,
                    relativePath);

            if (System.IO.File.Exists(
                fullPath))
            {
                System.IO.File.Delete(
                    fullPath);
            }
        }
    }
}