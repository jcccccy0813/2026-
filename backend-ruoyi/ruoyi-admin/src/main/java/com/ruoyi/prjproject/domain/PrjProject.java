package com.ruoyi.prjproject.domain;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import java.math.BigDecimal;
import java.util.Date;

@Data
public class PrjProject {

    @JsonProperty("Id")
    private Integer Id;

    @JsonProperty("PrjName")
    private String PrjName;

    @JsonProperty("PrjCode")
    private String PrjCode;

    @JsonProperty("PrjType")
    private Long PrjType;

    @JsonProperty("PrjStatus")
    private String PrjStatus;

    @JsonProperty("PrjDesc")
    private String PrjDesc;

    @JsonProperty("Manager")
    private String Manager;

    @JsonProperty("Money")
    private BigDecimal Money;

    @JsonProperty("Remark")
    private String Remark;

    @JsonProperty("CreateTime")
    private Date CreateTime;
}