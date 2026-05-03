using GroceryTracker.Domain.Entities;
using GroceryTracker.Infrastructure.Data;
using GroceryTracker.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryTracker.Infrastructure.Repositories.Implementations
{
    public class GroceryTaskRepository : IGroceryTaskRepository
    {
        private readonly AppDbContext _context;

        public GroceryTaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GroceryTask>> GetByUser(int userId)
        {
            return await _context.GroceryTasks
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

        public async Task Add(GroceryTask task)
        {
            _context.GroceryTasks.Add(task);
            await _context.SaveChangesAsync();
        }
    }
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAll();
        Task Add(Category category);
    }
}
