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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class DataPoint : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例对象维度组合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dimensions")]
        public Dimension[] Dimensions{ get; set; }

        /// <summary>
        /// <p>时间戳数组，表示那些时间点有数据，缺失的时间戳，没有数据点，可以理解为掉点了</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamps")]
        public float?[] Timestamps{ get; set; }

        /// <summary>
        /// <p>监控值数组，该数组和Timestamps一一对应</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Values")]
        public float?[] Values{ get; set; }

        /// <summary>
        /// <p>监控值数组，该数组和Timestamps一一对应</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxValues")]
        public float?[] MaxValues{ get; set; }

        /// <summary>
        /// <p>监控值数组，该数组和Timestamps一一对应</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinValues")]
        public float?[] MinValues{ get; set; }

        /// <summary>
        /// <p>监控值数组，该数组和Timestamps一一对应</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvgValues")]
        public float?[] AvgValues{ get; set; }

        /// <summary>
        /// <p>监控值数组，该数组和Timestamps一一对应</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("P50Values")]
        public float?[] P50Values{ get; set; }

        /// <summary>
        /// <p>监控值数组，该数组和Timestamps一一对应</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("P90Values")]
        public float?[] P90Values{ get; set; }

        /// <summary>
        /// <p>监控值数组，该数组和Timestamps一一对应</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("P95Values")]
        public float?[] P95Values{ get; set; }

        /// <summary>
        /// <p>监控值数组，该数组和Timestamps一一对应</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("P99Values")]
        public float?[] P99Values{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Dimensions.", this.Dimensions);
            this.SetParamArraySimple(map, prefix + "Timestamps.", this.Timestamps);
            this.SetParamArraySimple(map, prefix + "Values.", this.Values);
            this.SetParamArraySimple(map, prefix + "MaxValues.", this.MaxValues);
            this.SetParamArraySimple(map, prefix + "MinValues.", this.MinValues);
            this.SetParamArraySimple(map, prefix + "AvgValues.", this.AvgValues);
            this.SetParamArraySimple(map, prefix + "P50Values.", this.P50Values);
            this.SetParamArraySimple(map, prefix + "P90Values.", this.P90Values);
            this.SetParamArraySimple(map, prefix + "P95Values.", this.P95Values);
            this.SetParamArraySimple(map, prefix + "P99Values.", this.P99Values);
        }
    }
}

