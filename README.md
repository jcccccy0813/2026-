# 2026 工程基础与创新设计项目代码

本仓库按报告中的工程结构整理，包含一个前端工程和三个后端工程。

## 目录结构

- `frontend-vue/`：Vue3 + TypeScript + Vite + Element Plus 前端工程，项目管理页面位于 `src/views/project/index.vue`。
- `backend-flask/`：Flask + SQLAlchemy + Pydantic 后端工程，项目管理接口位于 `src/apps/routes/project_info_routes.py`。
- `backend-dotnet/`：ASP.NET Core + EF Core 后端工程，项目管理接口位于 `WebAppCore/Controllers/ProjectInfoController.cs`。
- `backend-ruoyi/`：RuoYi Spring Boot + MyBatis 后端工程，项目管理接口位于 `ruoyi-admin/src/main/java/com/ruoyi/prjproject/controller/PrjProjectController.java`。

## 说明

仓库已排除依赖目录、构建产物、IDE缓存、日志、环境文件、安装包和大型静态第三方库。运行项目时请按各子工程原有方式安装依赖并配置数据库连接。
