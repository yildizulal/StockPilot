using StockPilot.DataAccess.Repositories;
using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockPilot.Business.Services
{
    public class DashboardService
    {
        private readonly DashboardRepository _dashboardRepository;

        public DashboardService() {
            _dashboardRepository = new DashboardRepository();
        }

        //DASHBOARD STATICS 

        public DashboardStats GetDashboardStats()
        {
            return _dashboardRepository.GetDashboardStats();
        }

        //CATEGORY DISTRIBUTION

        public List<CategoryDistribution> GetCategoryDistribution()
        {
            return _dashboardRepository.GetCategoryDistribution();
        }

        //CRITICAL STOCK PRODUCTS 

        public List<Product> GetCriticalStockProducts()
        {
            return _dashboardRepository.GetCriticalStockProducts();
        }
    }
}


