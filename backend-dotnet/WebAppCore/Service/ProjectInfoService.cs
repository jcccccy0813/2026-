using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAppCore.DbModel;
using WebAppCore.Repository.Interfaces;
using WebAppCore.Service.Interfaces;
using WebAppCore.ViewModel;
using WebAppCore.ViewModels;

namespace WebAppCore.Service
{
    public class ProjectInfoService : IProjectInfoService
    {
        private readonly IProjectInfoDAL _dal;
        private readonly IMapper _mapper;

        public ProjectInfoService(IProjectInfoDAL dal, IMapper mapper)
        {
            _dal = dal;
            _mapper = mapper;
        }

        public async Task<List<ProjectInfoModel>> GetListAsync(string? prjName, string? prjStatus)
        {
            var query = _dal.LoadEntities<uint>(
                x => x.DeleteTime == null
                     && (string.IsNullOrEmpty(prjName) || x.PrjName.Contains(prjName))
                     && (string.IsNullOrEmpty(prjStatus) || x.PrjStatus == prjStatus),
                x => x.Id,
                false
            );

            var entities = await query.ToListAsync();
            return _mapper.Map<List<ProjectInfoModel>>(entities);
        }

        // 【修改点】：int 改为 uint
        public async Task<ProjectInfoModel> GetByIdAsync(uint id)
        {
            var entity = _dal.Find(id);
            return await Task.FromResult(_mapper.Map<ProjectInfoModel>(entity));
        }

        public async Task<bool> AddAsync(ProjectInfoModel model, string currentUser)
        {
            var entity = _mapper.Map<ProjectInfo>(model);
            entity.CreateBy = currentUser;
            entity.UpdateBy = currentUser;
            entity.CreateTime = DateTime.Now;
            entity.UpdateTime = DateTime.Now;

            _dal.Add(entity, true);
            return await Task.FromResult(true);
        }

        // 【修改点】：int 改为 uint
        public async Task<bool> UpdateAsync(uint id, ProjectInfoModel model, string currentUser)
        {
            var entity = _dal.Find(id);
            if (entity == null) return false;

            _mapper.Map(model, entity);

            entity.Id = id; // 现在都是 uint，不需要 (uint)id 强转了
            entity.UpdateBy = currentUser;
            entity.UpdateTime = DateTime.Now;

            bool result = _dal.Update(entity, true);
            return await Task.FromResult(result);
        }

        // 【修改点】：int 改为 uint
        public async Task<bool> DeleteAsync(uint id, string currentUser)
        {
            var entity = _dal.Find(id);
            if (entity == null) return false;

            entity.DeleteTime = DateTime.Now;
            entity.UpdateBy = currentUser;

            bool result = _dal.Update(entity, true);
            return await Task.FromResult(result);
        }
    }
}