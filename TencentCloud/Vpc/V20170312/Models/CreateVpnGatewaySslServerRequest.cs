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

    public class CreateVpnGatewaySslServerRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>VPN网关实例ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpnGatewayId")]
        public string VpnGatewayId{ get; set; }

        /// <summary>
        /// <p>SSL-VPN-SERVER 实例名称，长度不超过60个字节。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SslVpnServerName")]
        public string SslVpnServerName{ get; set; }

        /// <summary>
        /// <p>客户端地址网段。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteAddress")]
        public string RemoteAddress{ get; set; }

        /// <summary>
        /// <p>云端地址（CIDR）列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalAddress")]
        public string[] LocalAddress{ get; set; }

        /// <summary>
        /// <p>SSL VPN服务端监听协议。当前仅支持 UDP，默认UDP。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SslVpnProtocol")]
        public string SslVpnProtocol{ get; set; }

        /// <summary>
        /// <p>SSL VPN服务端监听协议端口，默认9798。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SslVpnPort")]
        public long? SslVpnPort{ get; set; }

        /// <summary>
        /// <p>认证算法。可选 &#39;SHA1&#39;, &#39;SHA224&#39;, &#39;SHA256&#39;, &#39;SHA384&#39;, &#39;SHA512&#39; 默认SHA1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntegrityAlgorithm")]
        public string IntegrityAlgorithm{ get; set; }

        /// <summary>
        /// <p>加密算法。可选 &#39;AES-128-CBC&#39;,&#39;AES-192-CBC&#39;, &#39;AES-256-CBC&#39;, &#39;AES-128-GCM&#39;, &#39;AES-192-GCM&#39;, &#39;AES-256-GCM&#39;。</p><p>默认值：AES-128-CBC</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptAlgorithm")]
        public string EncryptAlgorithm{ get; set; }

        /// <summary>
        /// <p>是否支持压缩。当前不支持压缩，默认False。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Compress")]
        public bool? Compress{ get; set; }

        /// <summary>
        /// <p>是否开启SSO认证。默认为False。该功能当前需要申请开白使用。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SsoEnabled")]
        public bool? SsoEnabled{ get; set; }

        /// <summary>
        /// <p>是否开启策略访问控制。默认为False</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessPolicyEnabled")]
        public bool? AccessPolicyEnabled{ get; set; }

        /// <summary>
        /// <p>SAML-DATA，开启SSO时传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SamlData")]
        public string SamlData{ get; set; }

        /// <summary>
        /// <p>指定绑定的标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>DNS Server 地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DnsServers")]
        public DnsServers DnsServers{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VpnGatewayId", this.VpnGatewayId);
            this.SetParamSimple(map, prefix + "SslVpnServerName", this.SslVpnServerName);
            this.SetParamSimple(map, prefix + "RemoteAddress", this.RemoteAddress);
            this.SetParamArraySimple(map, prefix + "LocalAddress.", this.LocalAddress);
            this.SetParamSimple(map, prefix + "SslVpnProtocol", this.SslVpnProtocol);
            this.SetParamSimple(map, prefix + "SslVpnPort", this.SslVpnPort);
            this.SetParamSimple(map, prefix + "IntegrityAlgorithm", this.IntegrityAlgorithm);
            this.SetParamSimple(map, prefix + "EncryptAlgorithm", this.EncryptAlgorithm);
            this.SetParamSimple(map, prefix + "Compress", this.Compress);
            this.SetParamSimple(map, prefix + "SsoEnabled", this.SsoEnabled);
            this.SetParamSimple(map, prefix + "AccessPolicyEnabled", this.AccessPolicyEnabled);
            this.SetParamSimple(map, prefix + "SamlData", this.SamlData);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamObj(map, prefix + "DnsServers.", this.DnsServers);
        }
    }
}

