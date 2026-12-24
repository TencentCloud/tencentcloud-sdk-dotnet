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

    public class CreatePublicNetworkInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>公网实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInstanceName")]
        public string NetworkInstanceName{ get; set; }

        /// <summary>
        /// <p>网络线路</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Line")]
        public string Line{ get; set; }

        /// <summary>
        /// <p>路由模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteMode")]
        public string RouteMode{ get; set; }

        /// <summary>
        /// <p>公网带宽（Mbps）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public long? Bandwidth{ get; set; }

        /// <summary>
        /// <p>BGP AS号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BgpAsNumber")]
        public long? BgpAsNumber{ get; set; }

        /// <summary>
        /// <p>BGP认证密码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BgpPassword")]
        public string BgpPassword{ get; set; }

        /// <summary>
        /// <p>公网实例类型</p><p>枚举值：</p><ul><li>standard： 标准型(默认)</li><li>custom： 自定义型(暂不支持创建)</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>OSPF Area ID，十进制整数。下发时转成点分格式（如 100 → 0.0.0.100），用于 OSPFv2/OSPFv3 接口的 area 配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OspfAreaId")]
        public ulong? OspfAreaId{ get; set; }

        /// <summary>
        /// <p>OSPF hello 报文间隔（秒）。dead 间隔不单独入参，由它派生：dead = hello × 10</p><p>默认值：1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OspfHelloInterval")]
        public ulong? OspfHelloInterval{ get; set; }

        /// <summary>
        /// <p>OSPF 接口 MD5 认证密码</p><p>入参限制：只能用于 OSPF 模式，可打印非空白 ASCII（码值 33 到 126），不能含空格和 &lt; &gt; &amp; &#39; &quot;  空字符串在 OSPF 模式内视同未设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OspfMd5Password")]
        public string OspfMd5Password{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "NetworkInstanceName", this.NetworkInstanceName);
            this.SetParamSimple(map, prefix + "Line", this.Line);
            this.SetParamSimple(map, prefix + "RouteMode", this.RouteMode);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamSimple(map, prefix + "BgpAsNumber", this.BgpAsNumber);
            this.SetParamSimple(map, prefix + "BgpPassword", this.BgpPassword);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "OspfAreaId", this.OspfAreaId);
            this.SetParamSimple(map, prefix + "OspfHelloInterval", this.OspfHelloInterval);
            this.SetParamSimple(map, prefix + "OspfMd5Password", this.OspfMd5Password);
        }
    }
}

