/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class Baseline : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 基线标准ID，编辑时需要填写
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaselineId")]
        public string BaselineId{ get; set; }

        /// <summary>
        /// 类别/来源：SUPPLIER(供应商)、OTHERS(其他)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// 基线标准名称，不超过60个字符，仅支持中英文、数字、下划线、短横、英文句号和空格，只能以中英文、数字开头
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 类型：CAPABILITY(功能)、EFFICIENCY(性能)、QUALITY(效果)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// 创建者信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public UserBriefInfo Creator{ get; set; }

        /// <summary>
        /// 负责人列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdministratorList")]
        public UserBriefInfo[] AdministratorList{ get; set; }

        /// <summary>
        /// 备注，最大长度512
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 模型名称，不超过60个字符，仅支持中英文、数字、下划线、短横、英文句号和空格，只能以中英文、数字开头
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// 供应商名称，当Source为SUPPLIER时不为空，不超过60个字符，仅支持中英文、数字、下划线、短横、英文句号和空格，只能以中英文、数字开头
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupplierName")]
        public string SupplierName{ get; set; }

        /// <summary>
        /// 评测任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 评测集基线指标的列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSetBaselineList")]
        public EvaluationSetBaseline[] EvaluationSetBaselineList{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 模型版本；历史数据允许为空
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// 模型卡型；历史数据允许为空
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GPUType")]
        public string GPUType{ get; set; }

        /// <summary>
        /// 配置管理中的模型 ID；与 SupplierId 同时非空表示 MANAGED，手工录入或历史数据允许为空
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationModelInfoId")]
        public string EvaluationModelInfoId{ get; set; }

        /// <summary>
        /// 配置管理中的供应商 ID；与 EvaluationModelInfoId 同时非空表示 MANAGED MANAGED 时后端使用配置覆盖 SupplierName、ModelName、Version 和 GPUType
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupplierId")]
        public string SupplierId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BaselineId", this.BaselineId);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamObj(map, prefix + "Creator.", this.Creator);
            this.SetParamArrayObj(map, prefix + "AdministratorList.", this.AdministratorList);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "SupplierName", this.SupplierName);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamArrayObj(map, prefix + "EvaluationSetBaselineList.", this.EvaluationSetBaselineList);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "GPUType", this.GPUType);
            this.SetParamSimple(map, prefix + "EvaluationModelInfoId", this.EvaluationModelInfoId);
            this.SetParamSimple(map, prefix + "SupplierId", this.SupplierId);
        }
    }
}

