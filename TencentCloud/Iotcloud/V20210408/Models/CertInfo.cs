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

namespace TencentCloud.Iotcloud.V20210408.Models
{
    using System.Collections.Generic;

    public class CertInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 证书名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertName")]
        public string CertName{ get; set; }

        /// <summary>
        /// 证书的序列号，16进制编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertSN")]
        public string CertSN{ get; set; }

        /// <summary>
        /// 证书颁发着名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssuerName")]
        public string IssuerName{ get; set; }

        /// <summary>
        /// 证书主题
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Subject")]
        public string Subject{ get; set; }

        /// <summary>
        /// 证书创建时间，秒级时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// 证书生效时间，秒级时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveTime")]
        public ulong? EffectiveTime{ get; set; }

        /// <summary>
        /// 证书失效时间，秒级时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public ulong? ExpireTime{ get; set; }

        /// <summary>
        /// X509证书内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertText")]
        public string CertText{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CertName", this.CertName);
            this.SetParamSimple(map, prefix + "CertSN", this.CertSN);
            this.SetParamSimple(map, prefix + "IssuerName", this.IssuerName);
            this.SetParamSimple(map, prefix + "Subject", this.Subject);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "EffectiveTime", this.EffectiveTime);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "CertText", this.CertText);
        }
    }
}

