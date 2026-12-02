using StockPilot.DataAccess.Repositories;
using StockPilot.Entities.Models;

namespace StockPilot.Business.Services
{
    public class ProductService
    {
        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _categoryRepository;

        public ProductService()
        {
            _productRepository = new ProductRepository();
            _categoryRepository = new CategoryRepository();
        }

        // =====================================
        // GET ALL PRODUCTS
        // =====================================

        public List<Product> GetAllProducts()
        {
            return _productRepository.GetAll();
        }

        // =====================================
        // GET PRODUCT BY ID
        // =====================================

        public Product? GetProductById(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "Geçersiz ürün ID.");

            return _productRepository.GetById(id);
        }

        // =====================================
        // ADD PRODUCT
        // =====================================

        public int AddProduct(Product product)
        {
            ValidateProduct(product);

            if (_productRepository.ExistsByBarcode(product.Barcode))
            {
                throw new InvalidOperationException(
                    "Bu barkod numarasıyla kayıtlı bir ürün zaten mevcut.");
            }

            return _productRepository.Add(product);
        }

        // =====================================
        // UPDATE PRODUCT
        // =====================================

        public bool UpdateProduct(Product product)
        {
            if (product.Id <= 0)
                throw new ArgumentException(
                    "Geçersiz ürün ID.");

            ValidateProduct(product);

            if (_productRepository.ExistsByBarcode(
                product.Barcode,
                product.Id))
            {
                throw new InvalidOperationException(
                    "Bu barkod başka bir üründe kullanılıyor.");
            }

            return _productRepository.Update(product);
        }

        // =====================================
        // DEACTIVATE PRODUCT
        // =====================================

        public bool DeactivateProduct(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "Geçersiz ürün ID.");

            return _productRepository.Deactivate(id);
        }

        // =====================================
        // ACTIVATE PRODUCT
        // =====================================

        public bool ActivateProduct(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "Geçersiz ürün ID.");

            Product? product = _productRepository.GetById(id);

            if (product == null)
                throw new InvalidOperationException(
                    "Ürün bulunamadı.");

            Category? category =
                _categoryRepository.GetById(product.CategoryId);

            if (category == null || !category.IsActive)
            {
                throw new InvalidOperationException(
                    "Ürünü aktifleştirmek için kategorisi aktif olmalıdır.");
            }

            return _productRepository.Activate(id);
        }

        // =====================================
        // CRITICAL STOCK
        // =====================================

        public List<Product> GetCriticalStockProducts()
        {
            return _productRepository.GetCriticalStockProducts();
        }

        // =====================================
        // VALIDATION
        // =====================================

        private void ValidateProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException(
                    "Ürün adı boş bırakılamaz.");

            if (product.Name.Length > 200)
                throw new ArgumentException(
                    "Ürün adı en fazla 200 karakter olabilir.");

            if (string.IsNullOrWhiteSpace(product.Barcode))
                throw new ArgumentException(
                    "Barkod numarası boş bırakılamaz.");

            if (product.Barcode.Length > 50)
                throw new ArgumentException(
                    "Barkod numarası en fazla 50 karakter olabilir.");

            if (product.PurchasePrice < 0)
                throw new ArgumentException(
                    "Alış fiyatı negatif olamaz.");

            if (product.SalePrice < 0)
                throw new ArgumentException(
                    "Satış fiyatı negatif olamaz.");

            if (product.StockQuantity < 0)
                throw new ArgumentException(
                    "Stok miktarı negatif olamaz.");

            if (product.MinimumStockLevel < 0)
                throw new ArgumentException(
                    "Minimum stok seviyesi negatif olamaz.");

            if (product.CategoryId <= 0)
                throw new ArgumentException(
                    "Geçerli bir kategori seçmelisiniz.");

            Category? category =
                _categoryRepository.GetById(product.CategoryId);

            if (category == null)
                throw new InvalidOperationException(
                    "Seçilen kategori bulunamadı.");

            if (!category.IsActive && product.IsActive)
                throw new InvalidOperationException(
                    "Aktif bir ürün için pasif kategori seçilemez.");
        }
    }
}