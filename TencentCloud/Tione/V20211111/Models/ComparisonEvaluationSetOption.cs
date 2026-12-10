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

    public class ComparisonEvaluationSetOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 效果评测的键为 Category 加评测项ID，性能评测额外包含压测配置名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public ComparisonEvaluationSetKey Key{ get; set; }

        /// <summary>
        /// 该评测项下的可选指标
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricOptions")]
        public ComparisonMetricOption[] MetricOptions{ get; set; }

        /// <summary>
        /// 是否为共同评测集：该评测类型下全部已选模型的 CurrentTask 都存在这个评测集键 交集按评测类型分别计算，不跨类型求交，否则混选效果和性能基线时必然为空
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCommon")]
        public bool? IsCommon{ get; set; }

        /// <summary>
        /// 每个评测类型默认选中该类型下第一个共同评测集 该类型没有共同评测集时不设默认项，由前端手工选择非共同项查看已有数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultSelected")]
        public bool? DefaultSelected{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Key.", this.Key);
            this.SetParamArrayObj(map, prefix + "MetricOptions.", this.MetricOptions);
            this.SetParamSimple(map, prefix + "IsCommon", this.IsCommon);
            this.SetParamSimple(map, prefix + "DefaultSelected", this.DefaultSelected);
        }
    }
}

