package com.ruoyi.prjproject.mapper;

import com.ruoyi.prjproject.domain.PrjProject;
import org.apache.ibatis.annotations.Mapper;
import java.util.List;

@Mapper
public interface PrjProjectMapper {
    List<PrjProject> selectPrjProjectList(PrjProject prjProject);
    PrjProject selectPrjProjectById(Integer id);
    int insertPrjProject(PrjProject prjProject);
    int updatePrjProject(PrjProject prjProject);
    int deletePrjProjectById(Integer id);
}