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

namespace TencentCloud.Edgezone.V20260401.Models
{
    using System.Collections.Generic;

    public class ModifyPublicNetworkInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>公网实例 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInstanceId")]
        public string NetworkInstanceId{ get; set; }

        /// <summary>
        /// <p>新实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInstanceName")]
        public string NetworkInstanceName{ get; set; }

        /// <summary>
        /// <p>新带宽</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public ulong? Bandwidth{ get; set; }

        /// <summary>
        /// <p>BGP AS号，仅BGP模式实例可修改，仅允许无服务器时修改</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BgpAsNumber")]
        public ulong? BgpAsNumber{ get; set; }

        /// <summary>
        /// <p>BGP认证密码，传空字符串表示清除密码，仅BGP模式实例可修改，仅允许无服务器时修改</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BgpPassword")]
        public string BgpPassword{ get; set; }

        /// <summary>
        /// <p>OSPF Area ID，十进制整数。下发时转成点分格式（如 100 → 0.0.0.100），用于 OSPFv2/OSPFv3 接口的 area 配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OspfAreaId")]
        public ulong? OspfAreaId{ get; set; }

        /// <summary>
        /// <p>OSPF hello 报文间隔（秒）。dead 间隔不单独入参，由它派生：dead = hello × 10</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OspfHelloInterval")]
        public ulong? OspfHelloInterval{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NetworkInstanceId", this.NetworkInstanceId);
            this.SetParamSimple(map, prefix + "NetworkInstanceName", this.NetworkInstanceName);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamSimple(map, prefix + "BgpAsNumber", this.BgpAsNumber);
            this.SetParamSimple(map, prefix + "BgpPassword", this.BgpPassword);
            this.SetParamSimple(map, prefix + "OspfAreaId", this.OspfAreaId);
            this.SetParamSimple(map, prefix + "OspfHelloInterval", this.OspfHelloInterval);
        }
    }
}

