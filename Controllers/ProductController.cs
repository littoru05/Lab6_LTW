using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Lab06_LTW.Models;

namespace Lab06_LTW.Controllers
{
    public class ProductController : Controller
    {
        private static List<Category> categories = new List<Category>
        {
            new Category{Id=1, Name="Điện thoại"},
            new Category{Id=2, Name="Laptop"},
            new Category{Id=3, Name="Phụ kiện"}
        };

        private static List<Product> products = new List<Product>();

        // GET: ProductController
        public ActionResult Index()
        {
            return View(products);
        }

        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            ViewBag.Categories = categories;
            return View(new Product());
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product, IFormFile file)
        {
            if (product.SalePrice > product.Price * 0.9f)
            {
                ModelState.AddModelError("SalePrice", "Giá khuyến mãi phải nhỏ hơn giá chuẩn 10%");
            }

            var categories = new List<Category>
            {
                new Category{Id = 1, Name="Điện thoại"},
                new Category{Id = 2, Name="Laptop"},
                new Category{Id = 3, Name="Phụ kiện"}
            };

            if (!categories.Any(c => c.Id == product.CategoryId))
            {
                ModelState.AddModelError("CategoryId", "Danh mục không hợp lệ");
            }

            if (!string.IsNullOrEmpty(product.Description))
            {
                if (product.Description.Length > 1500)
                {
                    ModelState.AddModelError("Description", "Mô tả không được vượt quá 1500 ký tự");
                }

                string[] bannedWords = { "die", "admin", "fack" };
                foreach (var word in bannedWords)
                {
                    if (product.Description.Contains(word, StringComparison.OrdinalIgnoreCase))
                    {
                        ModelState.AddModelError("Description", $"Mô tả chứa từ nhạy cảm: {word}");
                        break;
                    }
                }
            }
            if (file != null && file.Length > 0)
            {
                var fileName = Path.GetFileName(file.FileName);
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/products");

                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                product.Image = fileName;
            }
            else
            {
                ModelState.AddModelError("Image", "Phải chọn ảnh sản phẩm");
                return View(product);
            }

            product.Id = products.Count + 1;
            products.Add(product);

            Console.WriteLine($"Đã thêm sản phẩm: {product.Name}");

            return RedirectToAction(nameof(Index));
        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            ViewBag.Categories = categories;
            return View(product);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Product product, IFormFile file)
        {
            var existing = products.FirstOrDefault(p => p.Id == id);
            if (existing == null) return NotFound();

            // Nếu có file upload thì cập nhật ảnh mới
            if (file != null && file.Length > 0)
            {
                var fileName = Path.GetFileName(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/products", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                existing.Image = fileName;
            }

            // Luôn cập nhật thông tin còn lại (kể cả khi không thay đổi)
            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.SalePrice = product.SalePrice;
            existing.Description = product.Description;
            existing.CategoryId = product.CategoryId;
            existing.Category = categories.FirstOrDefault(c => c.Id == product.CategoryId);

            // ✅ Sau khi bấm "Cập nhật" thì luôn quay về Index
            return RedirectToAction(nameof(Index));
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: ProductController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product != null) products.Remove(product);
            return RedirectToAction(nameof(Index));

        }
    }
}
