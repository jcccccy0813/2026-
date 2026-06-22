using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAppCore.Service.Interfaces;
using WebAppCore.ViewModel;
using WebAppCore.ViewModels;

namespace WebAppCore.Controllers
{
    [ApiController]
    [Route("project")] // 之前改好的路径
    public class ProjectInfoController : ControllerBase
    {
        private readonly IProjectInfoService _service;

        public ProjectInfoController(IProjectInfoService service)
        {
            _service = service;
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetList([FromQuery] string? prjName, [FromQuery] string? prjStatus)
        {
            var data = await _service.GetListAsync(prjName, prjStatus);
            return Ok(new { code = 200, msg = "success", data = data, total = data.Count });
        }

        [HttpGet("{id}")]
        // 【修改点】：int 改为 uint
        public async Task<IActionResult> GetById(uint id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null)
                return Ok(new { code = 404, msg = "项目不存在或已删除", data = (object)null });

            return Ok(new { code = 200, msg = "success", data = data });
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ProjectInfoModel model)
        {
            string currentUser = "admin";
            var success = await _service.AddAsync(model, currentUser);
            return Ok(new { code = success ? 200 : 500, msg = success ? "新增成功" : "新增失败" });
        }

        [HttpPut("{id}")]
        // 【修改点】：int 改为 uint
        public async Task<IActionResult> Update(uint id, [FromBody] ProjectInfoModel model)
        {
            string currentUser = "admin";
            var success = await _service.UpdateAsync(id, model, currentUser);
            return Ok(new { code = success ? 200 : 500, msg = success ? "修改成功" : "修改失败或项目不存在" });
        }

        [HttpDelete("{id}")]
        // 【修改点】：int 改为 uint
        public async Task<IActionResult> Delete(uint id)
        {
            string currentUser = "admin";
            var success = await _service.DeleteAsync(id, currentUser);
            return Ok(new { code = success ? 200 : 500, msg = success ? "删除成功" : "删除失败或项目不存在" });
        }
    }
}