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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class ModifyCloudNativeAPIGatewayCertificateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 网关实例ID，格式如 gateway-xxxxxxxx。可通过DescribeCloudNativeAPIGateways接口获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// 证书ID，用于唯一标识一个证书。可通过DescribeCloudNativeAPIGatewayCertificates接口获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// SSL平台证书ID，当CertSource为ssl时必填。可在SSL证书管理控制台获取证书ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertId")]
        public string CertId{ get; set; }

        /// <summary>
        /// 证书来源类型：
        /// - ssl：SSL平台证书（默认值），需同时提供CertId
        /// - native：自定义证书，需同时提供Key和Crt
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertSource")]
        public string CertSource{ get; set; }

        /// <summary>
        /// 证书PEM格式的公钥内容，当CertSource为native时必填。需包含完整的证书链（含BEGIN CERTIFICATE和END CERTIFICATE标记）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Crt")]
        public string Crt{ get; set; }

        /// <summary>
        /// 证书私钥内容，当CertSource为native时必填。需包含完整的私钥内容（含BEGIN PRIVATE KEY/END PRIVATE KEY或BEGIN RSA PRIVATE KEY/END RSA PRIVATE KEY标记）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// 绑定的域名列表（已废弃）。如需修改证书的绑定域名，请使用UpdateCloudNativeAPIGatewayCertificateInfo接口。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindDomains")]
        [System.Obsolete]
        public string[] BindDomains{ get; set; }

        /// <summary>
        /// 证书名称（已废弃）。如需修改证书名称，请使用UpdateCloudNativeAPIGatewayCertificateInfo接口。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        [System.Obsolete]
        public string Name{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "CertId", this.CertId);
            this.SetParamSimple(map, prefix + "CertSource", this.CertSource);
            this.SetParamSimple(map, prefix + "Crt", this.Crt);
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamArraySimple(map, prefix + "BindDomains.", this.BindDomains);
            this.SetParamSimple(map, prefix + "Name", this.Name);
        }
    }
}

