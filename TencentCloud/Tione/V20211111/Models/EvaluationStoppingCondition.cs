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

    public class EvaluationStoppingCondition : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 最大并发数，达到后停止（容量探测模式下生效）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrency")]
        public long? MaxConcurrency{ get; set; }

        /// <summary>
        /// 最大运行时长（秒），达到后停止
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxDurationInSeconds")]
        public long? MaxDurationInSeconds{ get; set; }

        /// <summary>
        /// 最大失败率（0~1），达到后停止，例如 0.1 表示 10%
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxFailureRate")]
        public float? MaxFailureRate{ get; set; }

        /// <summary>
        /// token 最低生成速度，单位为 token/s，达到后停止
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinOutputThroughput")]
        public float? MinOutputThroughput{ get; set; }

        /// <summary>
        /// 其他终止条件列表，采用 key-value 结构，满足任一条件即触发停止
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Conditions")]
        public StoppingConditionItem[] Conditions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MaxConcurrency", this.MaxConcurrency);
            this.SetParamSimple(map, prefix + "MaxDurationInSeconds", this.MaxDurationInSeconds);
            this.SetParamSimple(map, prefix + "MaxFailureRate", this.MaxFailureRate);
            this.SetParamSimple(map, prefix + "MinOutputThroughput", this.MinOutputThroughput);
            this.SetParamArrayObj(map, prefix + "Conditions.", this.Conditions);
        }
    }
}

