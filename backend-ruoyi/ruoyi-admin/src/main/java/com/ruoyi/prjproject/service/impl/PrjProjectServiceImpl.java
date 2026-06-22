package com.ruoyi.prjproject.service.impl;

import com.ruoyi.prjproject.domain.PrjProject;
import com.ruoyi.prjproject.mapper.PrjProjectMapper;
import com.ruoyi.prjproject.service.IPrjProjectService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import java.util.List;

@Service
public class PrjProjectServiceImpl implements IPrjProjectService {

    @Autowired
    private PrjProjectMapper prjProjectMapper;

    @Override
    public List<PrjProject> selectPrjProjectList(PrjProject prjProject) {
        return prjProjectMapper.selectPrjProjectList(prjProject);
    }

    @Override
    public PrjProject selectPrjProjectById(Integer id) {
        return prjProjectMapper.selectPrjProjectById(id);
    }

    @Override
    public int insertPrjProject(PrjProject prjProject) {
        return prjProjectMapper.insertPrjProject(prjProject);
    }

    @Override
    public int updatePrjProject(PrjProject prjProject) {
        return prjProjectMapper.updatePrjProject(prjProject);
    }

    @Override
    public int deletePrjProjectById(Integer id) {
        return prjProjectMapper.deletePrjProjectById(id);
    }
}