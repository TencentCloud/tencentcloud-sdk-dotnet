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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class DefaultServerCertInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 服务器证书 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertId")]
        public string CertId{ get; set; }

        /// <summary>
        /// 证书备注名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// 证书类型，取值有：
        /// <li>default: 默认证书;</li>
        /// <li>upload:用户上传;</li>
        /// <li>managed:腾讯云托管。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 证书过期时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// 证书生效时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveTime")]
        public string EffectiveTime{ get; set; }

        /// <summary>
        /// 证书公用名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommonName")]
        public string CommonName{ get; set; }

        /// <summary>
        /// 证书SAN域名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubjectAltName")]
        public string[] SubjectAltName{ get; set; }

        /// <summary>
        /// 部署状态，取值有：
        /// <li>processing: 部署中；</li>
        /// <li>deployed: 已部署；</li>
        /// <li>failed: 部署失败。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Status为失败时,此字段返回失败原因。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// 证书算法。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignAlgo")]
        public string SignAlgo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CertId", this.CertId);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "EffectiveTime", this.EffectiveTime);
            this.SetParamSimple(map, prefix + "CommonName", this.CommonName);
            this.SetParamArraySimple(map, prefix + "SubjectAltName.", this.SubjectAltName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "SignAlgo", this.SignAlgo);
        }
    }
}

