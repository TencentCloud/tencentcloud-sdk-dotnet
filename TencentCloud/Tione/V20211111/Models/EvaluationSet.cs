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

    public class EvaluationSet : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 评测集ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSetId")]
        public string EvaluationSetId{ get; set; }

        /// <summary>
        /// 评测模式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 评测集
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dataset")]
        public SimpleCFSConfig Dataset{ get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public UserBriefInfo Creator{ get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdministratorList")]
        public UserBriefInfo[] AdministratorList{ get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 评测集标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeywordList")]
        public string[] KeywordList{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// 资源说明，示例：推荐 CPU 4核、内存 8G
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceRemark")]
        public string ResourceRemark{ get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// 用于记录性能评测的评测项中用户关注的指标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerformanceEvaluationMetricNameList")]
        public MetricIntro[] PerformanceEvaluationMetricNameList{ get; set; }

        /// <summary>
        /// 数据集就绪状态；CLS 日志数据回放评测项创建后，日志数据在后台异步拉取，本字段反映拉取进度 "PULLING": 数据集拉取中（尚未就绪） "READY":   数据集已就绪 "FAILED":  数据集拉取失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetStatus")]
        public string DatasetStatus{ get; set; }

        /// <summary>
        /// DatasetStatus 为 `FAILED` 时的失败原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetFailureReason")]
        public string DatasetFailureReason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EvaluationSetId", this.EvaluationSetId);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamObj(map, prefix + "Dataset.", this.Dataset);
            this.SetParamObj(map, prefix + "Creator.", this.Creator);
            this.SetParamArrayObj(map, prefix + "AdministratorList.", this.AdministratorList);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArraySimple(map, prefix + "KeywordList.", this.KeywordList);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "ResourceRemark", this.ResourceRemark);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamArrayObj(map, prefix + "PerformanceEvaluationMetricNameList.", this.PerformanceEvaluationMetricNameList);
            this.SetParamSimple(map, prefix + "DatasetStatus", this.DatasetStatus);
            this.SetParamSimple(map, prefix + "DatasetFailureReason", this.DatasetFailureReason);
        }
    }
}

