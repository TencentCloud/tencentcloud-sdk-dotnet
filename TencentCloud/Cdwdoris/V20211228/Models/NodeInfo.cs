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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class NodeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 用户IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// 节点状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 节点角色名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        /// 组件名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentName")]
        public string ComponentName{ get; set; }

        /// <summary>
        /// 节点角色
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeRole")]
        public string NodeRole{ get; set; }

        /// <summary>
        /// 节点上次重启的时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastRestartTime")]
        public string LastRestartTime{ get; set; }

        /// <summary>
        /// 节点所在可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// RIP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RIp")]
        public string RIp{ get; set; }

        /// <summary>
        /// 计算组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeGroupId")]
        public string ComputeGroupId{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 虚拟可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirtualZone")]
        public string VirtualZone{ get; set; }

        /// <summary>
        /// 是否有fdb
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasFDB")]
        public bool? HasFDB{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamSimple(map, prefix + "ComponentName", this.ComponentName);
            this.SetParamSimple(map, prefix + "NodeRole", this.NodeRole);
            this.SetParamSimple(map, prefix + "LastRestartTime", this.LastRestartTime);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "RIp", this.RIp);
            this.SetParamSimple(map, prefix + "ComputeGroupId", this.ComputeGroupId);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "VirtualZone", this.VirtualZone);
            this.SetParamSimple(map, prefix + "HasFDB", this.HasFDB);
        }
    }
}

