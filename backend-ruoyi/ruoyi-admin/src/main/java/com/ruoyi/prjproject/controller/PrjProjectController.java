package com.ruoyi.prjproject.controller;

import com.ruoyi.common.core.controller.BaseController;
import com.ruoyi.common.core.page.TableDataInfo;
import com.ruoyi.prjproject.domain.PrjProject;
import com.ruoyi.prjproject.service.IPrjProjectService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;
import java.util.List;

@RestController
@RequestMapping("/prjproject")
public class PrjProjectController extends BaseController {

    @Autowired
    private IPrjProjectService prjProjectService;

    @GetMapping("/list")
    public TableDataInfo list(PrjProject prjProject) {
        startPage();
        List<PrjProject> list = prjProjectService.selectPrjProjectList(prjProject);
        return getDataTable(list);
    }

    @GetMapping("/{id}")
    public Object getInfo(@PathVariable Integer id) {
        return success(prjProjectService.selectPrjProjectById(id));
    }

    @PostMapping
    public Object add(@RequestBody PrjProject prjProject) {
        return toAjax(prjProjectService.insertPrjProject(prjProject));
    }

    @PutMapping("/{id}")
    public Object edit(@PathVariable Integer id, @RequestBody PrjProject prjProject) {
        prjProject.setId(id);
        return toAjax(prjProjectService.updatePrjProject(prjProject));
    }

    @DeleteMapping("/{id}")
    public Object remove(@PathVariable Integer id) {
        return toAjax(prjProjectService.deletePrjProjectById(id));
    }
}