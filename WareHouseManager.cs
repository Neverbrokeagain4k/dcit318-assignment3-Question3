using System;

namespace DCIT318_Assignment.Question3
{
    // Question 3f: WareHouseManager class
    public class WareHouseManager
    {
        public InventoryRepository<ElectronicItem> Electronics { get; }
        public InventoryRepository<GroceryItem> Groceries { get; }

        public WareHouseManager()
        {
            Electronics = new InventoryRepository<ElectronicItem>();
            Groceries = new InventoryRepository<GroceryItem>();
        }

        public void SeedData()
        {
            try
            {
                // Add electronic items
                Electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "Dell", 24));
                Electronics.AddItem(new ElectronicItem(2, "Smartphone", 25, "Apple", 12));
                Electronics.AddItem(new ElectronicItem(3, "Tablet", 15, "Samsung", 18));

                // Add grocery items
                Groceries.AddItem(new GroceryItem(1, "Milk", 50, DateTime.Now.AddDays(7)));
                Groceries.AddItem(new GroceryItem(2, "Bread", 30, DateTime.Now.AddDays(3)));
                Groceries.AddItem(new GroceryItem(3, "Apples", 40, DateTime.Now.AddDays(10)));

                Console.WriteLine("Sample data added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding data: {ex.Message}");
            }
        }

        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            var items = repo.GetAllItems();
            var itemType = typeof(T).Name;
            Console.WriteLine($"\nAll {itemType}s:");
            foreach (var item in items)
            {
                Console.WriteLine($"  - {item}");
            }
        }

        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
        {
            try
            {
                var item = repo.GetItemById(id);
                repo.UpdateQuantity(id, item.Quantity + quantity);
                Console.WriteLine($"Stock increased for item ID {id}. New quantity: {item.Quantity}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error increasing stock: {ex.Message}");
            }
        }

        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
                Console.WriteLine($"Item with ID {id} removed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing item: {ex.Message}");
            }
        }

        public void TestExceptionHandling()
        {
            Console.WriteLine("\nTesting Exception Handling:");
            
            // Try to add duplicate item
            try
            {
                Electronics.AddItem(new ElectronicItem(1, "Duplicate Laptop", 5, "HP", 12));
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine($"Duplicate Item Error: {ex.Message}");
            }

            // Try to remove non-existent item
            try
            {
                Electronics.RemoveItem(999);
            }
            catch (ItemNotFoundException ex)
            {
                Console.WriteLine($"Item Not Found Error: {ex.Message}");
            }

            // Try to update with invalid quantity
            try
            {
                Electronics.UpdateQuantity(1, -10);
            }
            catch (InvalidQuantityException ex)
            {
                Console.WriteLine($"Invalid Quantity Error: {ex.Message}");
            }
        }
    }
}