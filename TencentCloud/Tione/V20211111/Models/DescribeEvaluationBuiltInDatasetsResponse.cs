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

    public class DescribeEvaluationBuiltInDatasetsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>内置的客观评测集</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjevalEntries")]
        public EvaluationDatasetCategoryEntry[] ObjevalEntries{ get; set; }

        /// <summary>
        /// <p>内置性能评测集配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuiltInEvaluationDatasetList")]
        public BuiltInEvaluationDataset[] BuiltInEvaluationDatasetList{ get; set; }

        /// <summary>
        /// <p>性能评测配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerformanceEvaluationConfigList")]
        public PerformanceEvaluationConfig[] PerformanceEvaluationConfigList{ get; set; }

        /// <summary>
        /// <p>性能评测指标组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerformanceEvaluationMetricGroupList")]
        public PerformanceEvaluationMetricGroup[] PerformanceEvaluationMetricGroupList{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "ObjevalEntries.", this.ObjevalEntries);
            this.SetParamArrayObj(map, prefix + "BuiltInEvaluationDatasetList.", this.BuiltInEvaluationDatasetList);
            this.SetParamArrayObj(map, prefix + "PerformanceEvaluationConfigList.", this.PerformanceEvaluationConfigList);
            this.SetParamArrayObj(map, prefix + "PerformanceEvaluationMetricGroupList.", this.PerformanceEvaluationMetricGroupList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

