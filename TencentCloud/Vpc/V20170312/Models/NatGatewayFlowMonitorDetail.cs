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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class NatGatewayFlowMonitorDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 来源`IP`。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIpAddress")]
        public string PrivateIpAddress{ get; set; }

        /// <summary>
        /// 入包量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InPkg")]
        public ulong? InPkg{ get; set; }

        /// <summary>
        /// 出包量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutPkg")]
        public ulong? OutPkg{ get; set; }

        /// <summary>
        /// 入流量，单位：`Byte`。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InTraffic")]
        public ulong? InTraffic{ get; set; }

        /// <summary>
        /// 出流量，单位：`Byte`。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutTraffic")]
        public ulong? OutTraffic{ get; set; }

        /// <summary>
        /// 并发连接数。仅标准型nat支持此参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConcurrentConnectionCount")]
        public ulong? ConcurrentConnectionCount{ get; set; }

        /// <summary>
        /// 新建连接速率。仅标准型nat支持此参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewConnectionRate")]
        public ulong? NewConnectionRate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PrivateIpAddress", this.PrivateIpAddress);
            this.SetParamSimple(map, prefix + "InPkg", this.InPkg);
            this.SetParamSimple(map, prefix + "OutPkg", this.OutPkg);
            this.SetParamSimple(map, prefix + "InTraffic", this.InTraffic);
            this.SetParamSimple(map, prefix + "OutTraffic", this.OutTraffic);
            this.SetParamSimple(map, prefix + "ConcurrentConnectionCount", this.ConcurrentConnectionCount);
            this.SetParamSimple(map, prefix + "NewConnectionRate", this.NewConnectionRate);
        }
    }
}

