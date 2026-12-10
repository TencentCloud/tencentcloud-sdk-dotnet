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

    public class DescribeBaselineComparisonDataResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 按评测类型分组返回，QUALITY 在前、EFFICIENCY 在后，组内共同评测集置顶
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSets")]
        public BaselineComparisonEvaluationSetOption[] EvaluationSets{ get; set; }

        /// <summary>
        /// 全部已选基线在上述评测集和指标上的原始值 雷达图、柱状图、基准模型差值和效果聚合指标由前端计算，后端不保存选择
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricPoints")]
        public ComparisonMetricPoint[] MetricPoints{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "EvaluationSets.", this.EvaluationSets);
            this.SetParamArrayObj(map, prefix + "MetricPoints.", this.MetricPoints);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

