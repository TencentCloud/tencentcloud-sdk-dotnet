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

    public class CreateVpnGatewaySslClientRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>SSL-VPN-SERVER 实例ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SslVpnServerId")]
        public string SslVpnServerId{ get; set; }

        /// <summary>
        /// <p>SSL-VPN-CLIENT实例Name。不可和SslVpnClientNames同时使用。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SslVpnClientName")]
        public string SslVpnClientName{ get; set; }

        /// <summary>
        /// <p>SSL-VPN-CLIENT实例Name数字。批量创建时使用。不可和SslVpnClientName同时使用。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SslVpnClientNames")]
        public string[] SslVpnClientNames{ get; set; }

        /// <summary>
        /// <p>指定绑定的标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SslVpnServerId", this.SslVpnServerId);
            this.SetParamSimple(map, prefix + "SslVpnClientName", this.SslVpnClientName);
            this.SetParamArraySimple(map, prefix + "SslVpnClientNames.", this.SslVpnClientNames);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

