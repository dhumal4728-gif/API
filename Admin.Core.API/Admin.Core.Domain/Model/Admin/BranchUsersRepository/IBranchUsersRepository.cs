using System.Threading.Tasks;

namespace Admin.Core.Domain.Model.Admin.BranchUsersRepository
{
    public interface IBranchUsersRepository
    {
        Task AddBranchUser(BranchUsersAggregate user);
        Task UpdateBranchUser(BranchUsersAggregate user);
        Task DeleteBranchUser(int id);
        Task<dynamic> GetBranchUserById(int id);
        Task<dynamic> GetAllBranchUsers();
    }
}
