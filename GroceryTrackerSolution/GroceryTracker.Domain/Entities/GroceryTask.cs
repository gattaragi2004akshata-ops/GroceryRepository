using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryTracker.Domain.Entities
{
    public class GroceryTask
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public int CategoryId { get; set; }

        public string? ItemName { get; set; }
        public string? Quantity { get; set; }

        public DateTime Date { get; set; }
    }
}
