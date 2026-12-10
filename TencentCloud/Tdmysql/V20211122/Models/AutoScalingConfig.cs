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

namespace TencentCloud.Tdmysql.V20211122.Models
{
    using System.Collections.Generic;

    public class AutoScalingConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>最小值</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RangeMin")]
        public float? RangeMin{ get; set; }

        /// <summary>
        /// <p>最大值</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RangeMax")]
        public float? RangeMax{ get; set; }

        /// <summary>
        /// <p>返回的 range 参数对应的资源类型</p><p>枚举值：</p><ul><li>cpu： 返回的是 cpu 调整返回限制，当不存在mem限制时代表 ccu</li><li>nodecount： 返回的是水平扩缩容的节点数限制范围</li><li>datadisk： 返回的是磁盘扩容的容量限制范围</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>是否允许升配</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScaleUpEnabled")]
        public bool? ScaleUpEnabled{ get; set; }

        /// <summary>
        /// <p>是否允许降配</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScaleDownEnabled")]
        public bool? ScaleDownEnabled{ get; set; }

        /// <summary>
        /// <p>触发阈值（%）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThresholdPercent")]
        public long? ThresholdPercent{ get; set; }

        /// <summary>
        /// <p>变配步长</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Step")]
        public float? Step{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RangeMin", this.RangeMin);
            this.SetParamSimple(map, prefix + "RangeMax", this.RangeMax);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ScaleUpEnabled", this.ScaleUpEnabled);
            this.SetParamSimple(map, prefix + "ScaleDownEnabled", this.ScaleDownEnabled);
            this.SetParamSimple(map, prefix + "ThresholdPercent", this.ThresholdPercent);
            this.SetParamSimple(map, prefix + "Step", this.Step);
        }
    }
}

