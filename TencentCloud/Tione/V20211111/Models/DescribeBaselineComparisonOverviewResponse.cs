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

    public class DescribeBaselineComparisonOverviewResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 去重后的模型身份数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelCount")]
        public long? ModelCount{ get; set; }

        /// <summary>
        /// 可对比基线数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaselineCount")]
        public long? BaselineCount{ get; set; }

        /// <summary>
        /// 去重后的评测集键数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSetCount")]
        public long? EvaluationSetCount{ get; set; }

        /// <summary>
        /// 去重后的评测集键加指标名组合数，同名指标分属不同评测集时分别计数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricCount")]
        public long? MetricCount{ get; set; }

        /// <summary>
        /// 按模型身份聚合的基线摘要，按模型名称、供应商、版本、卡型升序
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Models")]
        public BaselineComparisonModelSummary[] Models{ get; set; }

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
            this.SetParamSimple(map, prefix + "ModelCount", this.ModelCount);
            this.SetParamSimple(map, prefix + "BaselineCount", this.BaselineCount);
            this.SetParamSimple(map, prefix + "EvaluationSetCount", this.EvaluationSetCount);
            this.SetParamSimple(map, prefix + "MetricCount", this.MetricCount);
            this.SetParamArrayObj(map, prefix + "Models.", this.Models);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

