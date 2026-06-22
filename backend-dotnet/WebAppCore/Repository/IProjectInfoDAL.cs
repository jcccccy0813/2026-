using WebAppCore.DbModel;
using IRepository;

namespace WebAppCore.Repository.Interfaces
{
    // 直接继承 IBaseRepository，指定实体为 ProjectInfo，主键类型为 int
    public interface IProjectInfoDAL : IBaseRepository<ProjectInfo, uint>
    {
        // 如果以后有极其复杂的报表 SQL，再写到这里；普通的增删改查基类全包了！
    }
}