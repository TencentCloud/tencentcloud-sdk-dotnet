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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class ModifyDomainHttpConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Makers 站点 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>要修改 HTTP 配置的域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>IPv6 开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ipv6")]
        public SwitchConfig Ipv6{ get; set; }

        /// <summary>
        /// <p>HTTP/2 开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Http2")]
        public SwitchConfig Http2{ get; set; }

        /// <summary>
        /// <p>OCSP 装订开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OcspStapling")]
        public SwitchConfig OcspStapling{ get; set; }

        /// <summary>
        /// <p>强制 HTTPS 跳转</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceRedirect")]
        public ForceRedirectConfig ForceRedirect{ get; set; }

        /// <summary>
        /// <p>HSTS 配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hsts")]
        public HstsConfig Hsts{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamObj(map, prefix + "Ipv6.", this.Ipv6);
            this.SetParamObj(map, prefix + "Http2.", this.Http2);
            this.SetParamObj(map, prefix + "OcspStapling.", this.OcspStapling);
            this.SetParamObj(map, prefix + "ForceRedirect.", this.ForceRedirect);
            this.SetParamObj(map, prefix + "Hsts.", this.Hsts);
        }
    }
}

