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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class AIAgentMachineInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>机器所属专区类型</p><p>枚举值：</p><ul><li>CVM：云服务器</li><li>BM：黑石</li><li>ECM：边缘计算</li><li>LH：轻量应用服务器</li><li>EKS-NATIVE：TKE原生节点</li><li>Other：混合云专区</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineType")]
        public string MachineType{ get; set; }

        /// <summary>
        /// <p>主机 agent 状态</p><p>枚举值：</p><ul><li>在线： ONLINE</li><li>离线： OFFLINE</li><li>未安装： UNINSTALL</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentStatus")]
        public string AgentStatus{ get; set; }

        /// <summary>
        /// <p>公网 IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WanIP")]
        public string WanIP{ get; set; }

        /// <summary>
        /// <p>内网 IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIP")]
        public string PrivateIP{ get; set; }

        /// <summary>
        /// <p>资产标签列表，包含标签 ID、键值、中英文名称和颜色</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagItems")]
        public MiniTagItem[] TagItems{ get; set; }

        /// <summary>
        /// <p>云主机唯一标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// <p>地域数字 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public long? RegionId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MachineType", this.MachineType);
            this.SetParamSimple(map, prefix + "AgentStatus", this.AgentStatus);
            this.SetParamSimple(map, prefix + "WanIP", this.WanIP);
            this.SetParamSimple(map, prefix + "PrivateIP", this.PrivateIP);
            this.SetParamArrayObj(map, prefix + "TagItems.", this.TagItems);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
        }
    }
}

