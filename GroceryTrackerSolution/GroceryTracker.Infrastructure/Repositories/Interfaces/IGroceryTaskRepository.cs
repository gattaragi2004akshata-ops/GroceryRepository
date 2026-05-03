using GroceryTracker.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryTracker.Infrastructure.Repositories.Interfaces
{
    public interface IGroceryTaskRepository
    {
        Task<IEnumerable<GroceryTask>> GetByUser(int userId);
        Task Add(GroceryTask task);
    }
}
