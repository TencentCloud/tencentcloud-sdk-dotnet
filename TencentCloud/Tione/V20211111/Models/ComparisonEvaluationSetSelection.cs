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
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class ComparisonEvaluationSetSelection : AbstractModel
    {
        
        /// <summary>
        /// 评测项键；其中 Category 必须与执行记录的评测类别一致，否则报参数错误
        /// </summary>
        [JsonProperty("EvaluationSet")]
        public ComparisonEvaluationSetKey EvaluationSet{ get; set; }

        /// <summary>
        /// 该评测项下要查询的指标名称；只返回请求指标与该评测项候选指标的交集
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [JsonProperty("MetricNames")]
        public string[] MetricNames{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "EvaluationSet.", this.EvaluationSet);
            this.SetParamArraySimple(map, prefix + "MetricNames.", this.MetricNames);
        }
    }
}

