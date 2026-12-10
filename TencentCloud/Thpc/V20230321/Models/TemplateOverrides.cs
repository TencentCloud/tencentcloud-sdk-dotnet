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

namespace TencentCloud.Thpc.V20230321.Models
{
    using System.Collections.Generic;

    public class TemplateOverrides : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>候选机型族列表，最多 10 个。MULTI_CARD 模式的明确标志字段。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceFamilies")]
        public string[] InstanceFamilies{ get; set; }

        /// <summary>
        /// <p>每节点 GPU 卡数。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuCountPerNode")]
        public long? GpuCountPerNode{ get; set; }

        /// <summary>
        /// <p>是否启用混合 GPU 卡数折算，默认 false。未传时保持已持久化的混卡开关。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableMixedGpuCount")]
        public bool? EnableMixedGpuCount{ get; set; }

        /// <summary>
        /// <p>是否启用多可用区扩容。未传时保持已持久化的分区策略，局部更新不得覆盖。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableMultiZone")]
        public bool? EnableMultiZone{ get; set; }

        /// <summary>
        /// <p>是否开启按作业负载自动伸缩。开启后扩容数量由队列中排队作业的实际资源需求（节点数 / GPU 卡数）决定；关闭（默认）时按 DesiredCapacity 配额收敛。仅支持 Slurm 集群与同构队列，由服务端校验。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableJobLoadAutoscaling")]
        public bool? EnableJobLoadAutoscaling{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "InstanceFamilies.", this.InstanceFamilies);
            this.SetParamSimple(map, prefix + "GpuCountPerNode", this.GpuCountPerNode);
            this.SetParamSimple(map, prefix + "EnableMixedGpuCount", this.EnableMixedGpuCount);
            this.SetParamSimple(map, prefix + "EnableMultiZone", this.EnableMultiZone);
            this.SetParamSimple(map, prefix + "EnableJobLoadAutoscaling", this.EnableJobLoadAutoscaling);
        }
    }
}

