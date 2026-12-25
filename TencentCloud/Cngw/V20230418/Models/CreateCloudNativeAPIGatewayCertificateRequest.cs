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

    public class CreateCloudNativeAPIGatewayCertificateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ssl平台证书 Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertId")]
        public string CertId{ get; set; }

        /// <summary>
        /// <p>网关ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>绑定的域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindDomains")]
        public string[] BindDomains{ get; set; }

        /// <summary>
        /// <p>证书名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>证书类型</p><p>枚举值：</p><ul><li>SVR：  服务证书</li><li>CA： CA证书</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertType")]
        public string CertType{ get; set; }

        /// <summary>
        /// <p>证书用途</p><p>枚举值：</p><ul><li>SERVER： 作为服务端证书</li><li>CLIENT： 作为客户端证书</li></ul><p>默认值：SERVER</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertUsage")]
        public string CertUsage{ get; set; }

        /// <summary>
        /// <p>证书私钥（已废弃，请使用 CertId 通过SSL平台管理证书）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        [System.Obsolete]
        public string Key{ get; set; }

        /// <summary>
        /// <p>证书PEM格式内容（已废弃，请使用 CertId 通过SSL平台管理证书）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Crt")]
        [System.Obsolete]
        public string Crt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CertId", this.CertId);
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamArraySimple(map, prefix + "BindDomains.", this.BindDomains);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "CertType", this.CertType);
            this.SetParamSimple(map, prefix + "CertUsage", this.CertUsage);
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Crt", this.Crt);
        }
    }
}

