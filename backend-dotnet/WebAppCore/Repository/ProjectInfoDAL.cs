using WebAppCore.DbModel;
using Repository;
using WebAppCore.Repository.Interfaces;

namespace WebAppCore.Repository
{
    public class ProjectInfoDAL : BaseRepository<ProjectInfo, uint>, IProjectInfoDAL
    {
        // 将你们的 VueworkdbTeachContext 注入并传给基类
        public ProjectInfoDAL(VueworkdbTeachContext context) : base(context)
        {
        }
    }
}