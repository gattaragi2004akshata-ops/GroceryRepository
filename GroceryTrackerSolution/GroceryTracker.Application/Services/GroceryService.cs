using GroceryTracker.Domain.Entities;
using GroceryTracker.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryTracker.Application.Services
{
    public class GroceryService
    {
        private readonly IGroceryTaskRepository _repo;

        public GroceryService(IGroceryTaskRepository repo)
        {
            _repo = repo;
        }

        public async Task AddTask(GroceryTask task)
        {
            await _repo.Add(task);
        }

        public async Task<IEnumerable<GroceryTask>> GetTasks(int userId)
        {
            return await _repo.GetByUser(userId);
        }
    }
}
