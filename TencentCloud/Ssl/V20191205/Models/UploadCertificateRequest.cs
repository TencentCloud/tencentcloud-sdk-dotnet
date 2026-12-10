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

namespace TencentCloud.Ssl.V20191205.Models
{
    using System.Collections.Generic;

    public class UploadCertificateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 证书内容。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificatePublicKey")]
        public string CertificatePublicKey{ get; set; }

        /// <summary>
        /// 私钥内容，证书类型为 SVR 时必填，为 CA 时可不填。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificatePrivateKey")]
        public string CertificatePrivateKey{ get; set; }

        /// <summary>
        /// 证书类型，默认 SVR。CA = CA证书，SVR = 服务器证书。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateType")]
        public string CertificateType{ get; set; }

        /// <summary>
        /// 备注名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// 项目 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public ulong? ProjectId{ get; set; }

        /// <summary>
        /// 证书用途/证书来源。“CLB，CDN，WAF，LIVE，DDOS”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateUse")]
        public string CertificateUse{ get; set; }

        /// <summary>
        /// 标签列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tags[] Tags{ get; set; }

        /// <summary>
        /// 相同的证书是否允许重复上传； true：允许上传相同指纹的证书；  false：不允许上传相同指纹的证书； 默认值：true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Repeatable")]
        public bool? Repeatable{ get; set; }

        /// <summary>
        /// 私钥密码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyPassword")]
        public string KeyPassword{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CertificatePublicKey", this.CertificatePublicKey);
            this.SetParamSimple(map, prefix + "CertificatePrivateKey", this.CertificatePrivateKey);
            this.SetParamSimple(map, prefix + "CertificateType", this.CertificateType);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "CertificateUse", this.CertificateUse);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "Repeatable", this.Repeatable);
            this.SetParamSimple(map, prefix + "KeyPassword", this.KeyPassword);
        }
    }
}

