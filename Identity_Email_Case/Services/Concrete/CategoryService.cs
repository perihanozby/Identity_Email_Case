using System.Data;
using Identity_Email_Case.Context;
using Identity_Email_Case.Entities;
using Identity_Email_Case.Enums;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Identity_Email_Case.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly EmailContext _context;

        private readonly ILogger<CategoryService> _logger;

        public CategoryService(
            EmailContext context,
            ILogger<CategoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Get all categories

        public async Task<List<MessageCategoryViewModel>>
            GetCategoriesAsync()
        {
            return await _context.Categories

                .AsNoTracking()

                .OrderBy(x => x.CategoryId)

                .Select(x => new MessageCategoryViewModel
                {
                    CategoryId = x.CategoryId,

                    CategoryName = x.CategoryName,

                    Color = x.Color,

                    IsAssigned = false
                })

                .ToListAsync();
        }



        // Get category selection for a message

        public async Task<List<MessageCategoryViewModel>>
            GetMessageCategoriesAsync(
                string userId,
                int messageId)
        {
            var stateId = await GetOwnedActiveStates(userId)

                .Where(x => x.MessageId == messageId)

                .Select(x => (int?)x.MessageUserStateId)

                .FirstOrDefaultAsync();

            if (!stateId.HasValue)
            {
                return new List<MessageCategoryViewModel>();
            }

            return await _context.Categories

                .AsNoTracking()

                .OrderBy(x => x.CategoryId)

                .Select(x => new MessageCategoryViewModel
                {
                    CategoryId = x.CategoryId,

                    CategoryName = x.CategoryName,

                    Color = x.Color,

                    IsAssigned =
                        _context.MessageCategories.Any(mc =>

                            mc.MessageUserStateId == stateId.Value &&

                            mc.CategoryId == x.CategoryId)
                })

                .ToListAsync();
        }



        // Assign or remove category

        public async Task<CategoryAssignmentResult>
            SetCategoryStatusAsync(
                string userId,
                int messageId,
                int categoryId,
                bool isAssigned)
        {
            try
            {
                await using var transaction =
                    await _context.Database
                        .BeginTransactionAsync(
                            IsolationLevel.Serializable);

                var stateId =
                    await GetOwnedActiveStates(userId)

                        .Where(x => x.MessageId == messageId)

                        .Select(x =>
                            (int?)x.MessageUserStateId)

                        .FirstOrDefaultAsync();

                if (!stateId.HasValue)
                {
                    return CategoryAssignmentResult
                        .MessageNotFound;
                }

                var categoryExists =
                    await _context.Categories

                        .AnyAsync(x =>
                            x.CategoryId == categoryId);

                if (!categoryExists)
                {
                    return CategoryAssignmentResult
                        .CategoryNotFound;
                }

                var assignmentQuery =
                    _context.MessageCategories

                        .Where(x =>
                            x.MessageUserStateId ==
                                stateId.Value &&

                            x.CategoryId == categoryId);

                if (isAssigned)
                {
                    var alreadyAssigned =
                        await assignmentQuery.AnyAsync();

                    if (!alreadyAssigned)
                    {
                        var messageCategory =
                            new MessageCategory
                            {
                                MessageUserStateId =
                                    stateId.Value,

                                CategoryId = categoryId
                            };

                        _context.MessageCategories
                            .Add(messageCategory);

                        await _context.SaveChangesAsync();
                    }
                }
                else
                {
                    await assignmentQuery
                        .ExecuteDeleteAsync();
                }

                await transaction.CommitAsync();

                return CategoryAssignmentResult.Success;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Category assignment failed. " +
                    "MessageId: {MessageId}, " +
                    "CategoryId: {CategoryId}",
                    messageId,
                    categoryId);

                return CategoryAssignmentResult.Failed;
            }
        }



        // User ownership and active message control

        private IQueryable<MessageUserState>
            GetOwnedActiveStates(string userId)
        {
            return _context.MessageUserStates

                .Where(x =>
                    x.UserId == userId &&

                    !x.IsDeleted &&

                    !x.IsPermanentlyDeleted &&

                    !x.Message.IsDraft &&

                    (
                        x.Message.SenderId == userId ||

                        x.Message.ReceiverId == userId
                    ));
        }
    }
}