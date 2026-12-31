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

namespace TencentCloud.Tem.V20210701.Models
{
    using System.Collections.Generic;

    public class IngressTls : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// host 数组, 空数组表示全部域名的默认证书
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hosts")]
        public string[] Hosts{ get; set; }

        /// <summary>
        /// secret name，如使用证书，则填空字符串
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// SSL 证书 ID，可在 SSL 证书控制台证书管理页面查看，或通过 SSL 证书列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateId")]
        public string CertificateId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Hosts.", this.Hosts);
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "CertificateId", this.CertificateId);
        }
    }
}

