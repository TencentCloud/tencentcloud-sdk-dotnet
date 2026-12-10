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

    public class ModelDatasetMetrics : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 评测集索引，从1开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetIndex")]
        public ulong? DatasetIndex{ get; set; }

        /// <summary>
        /// 该模型在该数据集上的分数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetScore")]
        public float? DatasetScore{ get; set; }

        /// <summary>
        /// 该分数是否无效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsScoreInvalid")]
        public bool? IsScoreInvalid{ get; set; }

        /// <summary>
        /// 这个评测集占模型总分的权重，0~1的数字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetWeight")]
        public float? DatasetWeight{ get; set; }

        /// <summary>
        /// 该模型在该数据集下的所有指标和权重
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricsAndWeights")]
        public JudgedMetricAndWeight[] MetricsAndWeights{ get; set; }

        /// <summary>
        /// 失败的错误码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureCode")]
        public string FailureCode{ get; set; }

        /// <summary>
        /// 失败的错误信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureReason")]
        public string FailureReason{ get; set; }

        /// <summary>
        /// 透传对应模型、对应数据集的（Subject 为 `MODEL_DATASET`） Event 的 Status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 数据集名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetName")]
        public string DatasetName{ get; set; }

        /// <summary>
        /// 数据集类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetType")]
        public string DatasetType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatasetIndex", this.DatasetIndex);
            this.SetParamSimple(map, prefix + "DatasetScore", this.DatasetScore);
            this.SetParamSimple(map, prefix + "IsScoreInvalid", this.IsScoreInvalid);
            this.SetParamSimple(map, prefix + "DatasetWeight", this.DatasetWeight);
            this.SetParamArrayObj(map, prefix + "MetricsAndWeights.", this.MetricsAndWeights);
            this.SetParamSimple(map, prefix + "FailureCode", this.FailureCode);
            this.SetParamSimple(map, prefix + "FailureReason", this.FailureReason);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "DatasetName", this.DatasetName);
            this.SetParamSimple(map, prefix + "DatasetType", this.DatasetType);
        }
    }
}

