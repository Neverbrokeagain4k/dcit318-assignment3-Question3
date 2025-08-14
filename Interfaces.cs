namespace DCIT318_Assignment.Question3
{
    // Question 3a: Define marker interface for inventory items
    public interface IInventoryItem
    {
        int Id { get; }
        string Name { get; }
        int Quantity { get; set; }
    }
}