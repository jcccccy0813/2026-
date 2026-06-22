package com.ruoyi.prjproject.service;

import com.ruoyi.prjproject.domain.PrjProject;
import java.util.List;

public interface IPrjProjectService {
    List<PrjProject> selectPrjProjectList(PrjProject prjProject);
    PrjProject selectPrjProjectById(Integer id);
    int insertPrjProject(PrjProject prjProject);
    int updatePrjProject(PrjProject prjProject);
    int deletePrjProjectById(Integer id);
}