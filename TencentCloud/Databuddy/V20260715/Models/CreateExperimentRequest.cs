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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class CreateExperimentRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>工作空间ID（必填），可通过 ListWorkspaces 接口获取（返回 Items[].WorkspaceId）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>实验名称（必填），同一工作空间内唯一</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>实验类型（必填），取值：MACHINE_LEARNING（机器学习）/ CLASSIFICATION（分类）/ REGRESSION（回归）/ FORECASTING（时间序列预测）/ AGENT（智能体）。传入其他值将返回 InvalidParameter.ExperimentTypeInvalid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>实验描述（可选），建议长度不超过 1024 字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Studio目录树文件夹节点ID（可选），即实验所在的目录节点，可通过 ListFiles 接口获取（返回 Items[].Node.FileId）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StudioId")]
        public string StudioId{ get; set; }

        /// <summary>
        /// <p>实验标签列表（可选），由调用方自定义的 key/value 键值对（key、value 均为字符串），无需从其他接口获取；系统保留标签 key 会被忽略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public ExperimentTag[] Tags{ get; set; }

        /// <summary>
        /// <p>AutoML配置（可选，仅 Type 为 CLASSIFICATION/REGRESSION/FORECASTING 时需要），包含评估指标、搜索空间、最大运行时间/次数/并发等。未传时默认值：MaxRuntimeMinutes=60、MaxRunCount=100、MaxConcurrency=1；EvaluationMetric 与 SearchSpace 默认值见字段说明</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoMlConf")]
        public AutoMlConf AutoMlConf{ get; set; }

        /// <summary>
        /// <p>训练数据配置（可选，仅 AutoML 类型实验需要），指定训练数据表（Catalog.Schema.Table 三段式，可通过 ListCatalogs/ListSchemas/ListTables 接口获取）与目标标签列</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingData")]
        public TrainingData TrainingData{ get; set; }

        /// <summary>
        /// <p>计算资源组ID（Type 为 CLASSIFICATION/REGRESSION/FORECASTING 时必填，其他类型可选），指定实验运行所使用的计算资源，可通过 ListComputeResourceOptions 接口获取（返回 Resources[].BasicInfo.ResourceId）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "StudioId", this.StudioId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamObj(map, prefix + "AutoMlConf.", this.AutoMlConf);
            this.SetParamObj(map, prefix + "TrainingData.", this.TrainingData);
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
        }
    }
}

