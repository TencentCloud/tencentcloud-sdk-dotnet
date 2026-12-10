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

namespace TencentCloud.Apigateway.V20180808.Models
{
    using System.Collections.Generic;

    public class NetworkConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 最大出带宽
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternetMaxBandwidthOut")]
        public long? InternetMaxBandwidthOut{ get; set; }

        /// <summary>
        /// EnableInternetInbound信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableInternetInbound")]
        public bool? EnableInternetInbound{ get; set; }

        /// <summary>
        /// EnableInternetOutbound信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableInternetOutbound")]
        public bool? EnableInternetOutbound{ get; set; }

        /// <summary>
        /// InboundIpAddresses信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InboundIpAddresses")]
        public string[] InboundIpAddresses{ get; set; }

        /// <summary>
        /// OutboundIpAddresses信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutboundIpAddresses")]
        public string[] OutboundIpAddresses{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InternetMaxBandwidthOut", this.InternetMaxBandwidthOut);
            this.SetParamSimple(map, prefix + "EnableInternetInbound", this.EnableInternetInbound);
            this.SetParamSimple(map, prefix + "EnableInternetOutbound", this.EnableInternetOutbound);
            this.SetParamArraySimple(map, prefix + "InboundIpAddresses.", this.InboundIpAddresses);
            this.SetParamArraySimple(map, prefix + "OutboundIpAddresses.", this.OutboundIpAddresses);
        }
    }
}

