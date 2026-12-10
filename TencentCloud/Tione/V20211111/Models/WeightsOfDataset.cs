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

    public class WeightsOfDataset : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 评测集索引，从1开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetIndex")]
        public ulong? DatasetIndex{ get; set; }

        /// <summary>
        /// 该评测集分数占整体分数的权重
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weight")]
        public float? Weight{ get; set; }

        /// <summary>
        /// 指标的名称和权重
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricsWeights")]
        public WeightOfMetric[] MetricsWeights{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatasetIndex", this.DatasetIndex);
            this.SetParamSimple(map, prefix + "Weight", this.Weight);
            this.SetParamArrayObj(map, prefix + "MetricsWeights.", this.MetricsWeights);
        }
    }
}

