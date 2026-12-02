using StockPilot.DataAccess.Repositories;
using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockPilot.Business.Services
{
    public class StockMovementService
    {
        private readonly StockMovementRepository _repository;

        public StockMovementService()
        {
            _repository = new StockMovementRepository();
        }

        //ADD STOCK MOVEMENT

        public void AddStockMovement(StockMovement movement)
        {
            //1. NULL CONTROL 

            if (movement == null)
            {
                throw new ArgumentNullException(
                    nameof(movement));
            }

            //2. PRODUCT VALIDAATION

            if (movement.ProductId <= 0)
            {
                throw new ArgumentException("Please select a valid product.");
            }

            //3. QUANTITY VALIDATION

            if (movement.Quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }

            // 4.MOVEMENT TYPE VALIDATION

            movement.MovementType =
                movement.MovementType?.Trim().ToUpperInvariant()
                ?? string.Empty;

            if (movement.MovementType != "IN" &&
                movement.MovementType != "OUT")
            {
                throw new ArgumentException(
                    "Movement type must be IN or OUT.");
            }

            // 5. DESCRIPTION VALIDATION

            movement.Description =
                movement.Description?.Trim()
                ?? string.Empty;

            if (movement.Description.Length > 500)
            {
                throw new ArgumentException(
                    "Description cannot exceed 500 characters.");
            }

            // 6. SAVE TO DATABASE

            _repository.AddStockMovement(movement);
        }

        // GET ALL MOVEMENTS

        public List<StockMovement> GetAllMovements()
        {
            return _repository.GetAllMovements();
        }

        // GET MOVEMENTS BY PRODUCT
        public List<StockMovement> GetMovementsByProduct(
           int productId)
        {
            if (productId <= 0)
            {
                throw new ArgumentException(
                    "Please select a valid product.");
            }

            return _repository.GetMovementsByProduct(productId);
        }
    }
}
