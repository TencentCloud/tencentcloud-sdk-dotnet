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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class DescribeTopologyNewResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>节点集合</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nodes")]
        public TopologyNode[] Nodes{ get; set; }

        /// <summary>
        /// <p>边集合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Edges")]
        public TopologyEdgeNew[] Edges{ get; set; }

        /// <summary>
        /// <p>拓扑图是否有修改</p><p>枚举值：</p><ul><li>0： 拓扑图未修改</li><li>1： 拓扑图已修改</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopologyModifyFlag")]
        public long? TopologyModifyFlag{ get; set; }

        /// <summary>
        /// <p>节点数量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Selectors")]
        public SelectorView Selectors{ get; set; }

        /// <summary>
        /// <p>节点状态</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverviewStats")]
        public OverviewStats OverviewStats{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "Nodes.", this.Nodes);
            this.SetParamArrayObj(map, prefix + "Edges.", this.Edges);
            this.SetParamSimple(map, prefix + "TopologyModifyFlag", this.TopologyModifyFlag);
            this.SetParamObj(map, prefix + "Selectors.", this.Selectors);
            this.SetParamObj(map, prefix + "OverviewStats.", this.OverviewStats);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

