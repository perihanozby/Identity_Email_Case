
using Identity_Email_Case.ViewModels;

namespace Identity_Email_Case.Services.Abstract
{
    public interface IDraftService
    {
        Task<int?> SaveDraftAsync(
            string userId,
            SaveDraftViewModel model);

        Task<DraftListViewModel> GetDraftsAsync(
            string userId,
            string? searchTerm);

        Task<SaveDraftViewModel?> GetDraftAsync(
            string userId,
            int draftId);

        Task<bool> DeleteDraftAsync(
            string userId,
            int draftId);
    }
}
