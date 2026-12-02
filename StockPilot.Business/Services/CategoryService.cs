using StockPilot.DataAccess.Repositories;
using StockPilot.Entities.Models;

namespace StockPilot.Business.Services
{
    public class CategoryService
    {
        private readonly CategoryRepository _repository;

        public CategoryService()
        {
            _repository = new CategoryRepository();
        }

        // KATEGORİLERİ LİSTELE
        public List<Category> GetAllCategories()
        {
            return _repository.GetAll();
        }

        // ID'YE GÖRE KATEGORİ GETİR
        public Category? GetCategoryById(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "Geçersiz kategori ID.");

            return _repository.GetById(id);
        }

        // KATEGORİ EKLE
        public int AddCategory(Category category)
        {
            ValidateCategory(category);

            if (_repository.ExistsByName(category.Name))
                throw new InvalidOperationException(
                    "Bu isimde bir kategori zaten mevcut.");

            return _repository.Add(category);
        }

        // KATEGORİ GÜNCELLE
        public bool UpdateCategory(Category category)
        {
            if (category.Id <= 0)
                throw new ArgumentException(
                    "Geçersiz kategori ID.");

            ValidateCategory(category);

            if (_repository.ExistsByName(category.Name, category.Id))
                throw new InvalidOperationException(
                    "Bu isimde başka bir kategori zaten mevcut.");

            return _repository.Update(category);
        }

        // KATEGORİYİ PASİFE AL
        public bool DeactivateCategory(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "Geçersiz kategori ID.");

            return _repository.Deactivate(id);
        }

        // ORTAK DOĞRULAMA METODU
        private void ValidateCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(
                    nameof(category));

            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ArgumentException(
                    "Kategori adı boş bırakılamaz.");

            if (category.Name.Length > 100)
                throw new ArgumentException(
                    "Kategori adı en fazla 100 karakter olabilir.");

            if (category.Description.Length > 500)
                throw new ArgumentException(
                    "Açıklama en fazla 500 karakter olabilir.");
        }

        public bool ActivateCategory(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Geçersiz kategori ID.");

            return _repository.Activate(id);
        }
    }
}