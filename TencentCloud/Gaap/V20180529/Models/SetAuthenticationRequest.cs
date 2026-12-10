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

namespace TencentCloud.Gaap.V20180529.Models
{
    using System.Collections.Generic;

    public class SetAuthenticationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 监听器ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerId")]
        public string ListenerId{ get; set; }

        /// <summary>
        /// 需要进行高级配置的域名，该域名为监听器下的转发规则的域名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 基础认证开关，其中：
        /// 0，关闭基础认证；
        /// 1，开启基础认证。
        /// 默认为0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicAuth")]
        public long? BasicAuth{ get; set; }

        /// <summary>
        /// 通道认证开关，用于源站对Gaap的认证，其中：
        /// 0，关闭通道认证；
        /// 1，开启通道认证。
        /// 默认为0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GaapAuth")]
        public long? GaapAuth{ get; set; }

        /// <summary>
        /// 源站认证开关，用于Gaap对服务器的认证，其中：
        /// 0，关闭源站认证；
        /// 1，开启源站认证。
        /// 默认为0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealServerAuth")]
        public long? RealServerAuth{ get; set; }

        /// <summary>
        /// 基础认证配置ID，从证书管理页获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicAuthConfId")]
        public string BasicAuthConfId{ get; set; }

        /// <summary>
        /// 通道SSL证书ID，从证书管理页获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GaapCertificateId")]
        public string GaapCertificateId{ get; set; }

        /// <summary>
        /// 源站CA证书ID，从证书管理页获取。源站认证时，填写该参数或RealServerCertificateId参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealServerCertificateId")]
        public string RealServerCertificateId{ get; set; }

        /// <summary>
        /// 该字段已废弃，请使用创建规则和修改规则中的SNI功能。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealServerCertificateDomain")]
        public string RealServerCertificateDomain{ get; set; }

        /// <summary>
        /// 多源站CA证书ID，从证书管理页获取。源站认证时，填写该参数或RealServerCertificateId参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolyRealServerCertificateIds")]
        public string[] PolyRealServerCertificateIds{ get; set; }

        /// <summary>
        /// TLS支持的版本
        /// 支持TLSv1，TLSv1.1,TLSv1.2,TLSv1.3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TLSSupportVersion")]
        public string[] TLSSupportVersion{ get; set; }

        /// <summary>
        /// 支持的TLS密码套件，可选值为：
        /// [GAAP_TLS_CIPHERS_WIDE,GAAPTLS_CIPHERS_GENERAL,GAAPTLS_CIPHERS_STRICT]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TLSCiphers")]
        public string TLSCiphers{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ListenerId", this.ListenerId);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "BasicAuth", this.BasicAuth);
            this.SetParamSimple(map, prefix + "GaapAuth", this.GaapAuth);
            this.SetParamSimple(map, prefix + "RealServerAuth", this.RealServerAuth);
            this.SetParamSimple(map, prefix + "BasicAuthConfId", this.BasicAuthConfId);
            this.SetParamSimple(map, prefix + "GaapCertificateId", this.GaapCertificateId);
            this.SetParamSimple(map, prefix + "RealServerCertificateId", this.RealServerCertificateId);
            this.SetParamSimple(map, prefix + "RealServerCertificateDomain", this.RealServerCertificateDomain);
            this.SetParamArraySimple(map, prefix + "PolyRealServerCertificateIds.", this.PolyRealServerCertificateIds);
            this.SetParamArraySimple(map, prefix + "TLSSupportVersion.", this.TLSSupportVersion);
            this.SetParamSimple(map, prefix + "TLSCiphers", this.TLSCiphers);
        }
    }
}

