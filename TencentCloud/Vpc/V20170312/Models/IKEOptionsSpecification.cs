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

    public class IKEOptionsSpecification : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>加密算法，可选值：&#39;3DES-CBC&#39;, &#39;AES-CBC-128&#39;, &#39;AES-CBC-192&#39;, &#39;AES-CBC-256&#39;, &#39;DES-CBC&#39;, &#39;SM4&#39;,  &#39;AES128GCM128&#39;, &#39;AES192GCM128&#39;, &#39;AES256GCM128&#39;</p><p>默认值：3DES-CBC</p><p>仅4.0VPN网关支持 &#39;AES128GCM128&#39;, &#39;AES192GCM128&#39;, &#39;AES256GCM128&#39;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PropoEncryAlgorithm")]
        public string PropoEncryAlgorithm{ get; set; }

        /// <summary>
        /// <p>认证算法：可选值：&#39;MD5&#39;，&#39;SHA&#39;，&#39;SHA-256&#39;，&#39;SHA-512&#39;， 默认为SHA。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PropoAuthenAlgorithm")]
        public string PropoAuthenAlgorithm{ get; set; }

        /// <summary>
        /// <p>协商模式：可选值：&#39;AGGRESSIVE&#39;， &#39;MAIN&#39;，默认为MAIN。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExchangeMode")]
        public string ExchangeMode{ get; set; }

        /// <summary>
        /// <p>本端标识类型：可选值：&#39;ADDRESS&#39;, &#39;FQDN&#39;，默认为ADDRESS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalIdentity")]
        public string LocalIdentity{ get; set; }

        /// <summary>
        /// <p>对端标识类型：可选值：&#39;ADDRESS&#39;, &#39;FQDN&#39;，默认为ADDRESS</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteIdentity")]
        public string RemoteIdentity{ get; set; }

        /// <summary>
        /// <p>本端标识，当LocalIdentity选为ADDRESS时，LocalAddress必填。localAddress默认为vpn网关公网IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalAddress")]
        public string LocalAddress{ get; set; }

        /// <summary>
        /// <p>对端标识，当RemoteIdentity选为ADDRESS时，RemoteAddress必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteAddress")]
        public string RemoteAddress{ get; set; }

        /// <summary>
        /// <p>本端标识，当LocalIdentity选为FQDN时，LocalFqdnName必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalFqdnName")]
        public string LocalFqdnName{ get; set; }

        /// <summary>
        /// <p>对端标识，当remoteIdentity选为FQDN时，RemoteFqdnName必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteFqdnName")]
        public string RemoteFqdnName{ get; set; }

        /// <summary>
        /// <p>DH group，指定IKE交换密钥时使用的DH组，可选值：&#39;GROUP1&#39;, &#39;GROUP2&#39;, &#39;GROUP5&#39;, &#39;GROUP14&#39;, &#39;GROUP15&#39;, &#39;GROUP16&#39;, &#39;GROUP19&#39;, &#39;GROUP20&#39;, &#39;GROUP21&#39;, &#39;GROUP24&#39;，默认是GROUP1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DhGroupName")]
        public string DhGroupName{ get; set; }

        /// <summary>
        /// <p>IKE SA Lifetime，单位：秒，设置IKE SA的生存周期</p><p>取值范围：[60, 604800]</p><p>默认值：86400</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IKESaLifetimeSeconds")]
        public ulong? IKESaLifetimeSeconds{ get; set; }

        /// <summary>
        /// <p>IKE版本</p><p>枚举值：</p><ul><li>IKEV1： IKEV1版本</li><li>IKEV2： IKEV2版本</li></ul><p>默认值：IKEV1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IKEVersion")]
        public string IKEVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PropoEncryAlgorithm", this.PropoEncryAlgorithm);
            this.SetParamSimple(map, prefix + "PropoAuthenAlgorithm", this.PropoAuthenAlgorithm);
            this.SetParamSimple(map, prefix + "ExchangeMode", this.ExchangeMode);
            this.SetParamSimple(map, prefix + "LocalIdentity", this.LocalIdentity);
            this.SetParamSimple(map, prefix + "RemoteIdentity", this.RemoteIdentity);
            this.SetParamSimple(map, prefix + "LocalAddress", this.LocalAddress);
            this.SetParamSimple(map, prefix + "RemoteAddress", this.RemoteAddress);
            this.SetParamSimple(map, prefix + "LocalFqdnName", this.LocalFqdnName);
            this.SetParamSimple(map, prefix + "RemoteFqdnName", this.RemoteFqdnName);
            this.SetParamSimple(map, prefix + "DhGroupName", this.DhGroupName);
            this.SetParamSimple(map, prefix + "IKESaLifetimeSeconds", this.IKESaLifetimeSeconds);
            this.SetParamSimple(map, prefix + "IKEVersion", this.IKEVersion);
        }
    }
}

