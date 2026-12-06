using Identity_Email_Case.Enums;
using Identity_Email_Case.ViewModels;

namespace Identity_Email_Case.Services.Abstract
{
    public interface ICategoryService
    {
        Task<List<MessageCategoryViewModel>>
            GetCategoriesAsync();

        Task<List<MessageCategoryViewModel>>
            GetMessageCategoriesAsync(
                string userId,
                int messageId);

        Task<CategoryAssignmentResult>
            SetCategoryStatusAsync(
                string userId,
                int messageId,
                int categoryId,
                bool isAssigned);
    }
}