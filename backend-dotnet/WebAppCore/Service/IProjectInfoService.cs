using System.Collections.Generic;
using System.Threading.Tasks;
using WebAppCore.ViewModel;


namespace WebAppCore.Service.Interfaces
{
    public interface IProjectInfoService
    {
        Task<List<ProjectInfoModel>> GetListAsync(string prjName, string prjStatus);
        Task<ProjectInfoModel> GetByIdAsync(uint id);
        Task<bool> AddAsync(ProjectInfoModel model, string currentUser);
        Task<bool> UpdateAsync(uint id, ProjectInfoModel model, string currentUser);
        Task<bool> DeleteAsync(uint id, string currentUser);
    }
}