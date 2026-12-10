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

    public class ReplaceCertificateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 证书 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertificateId")]
        public string CertificateId{ get; set; }

        /// <summary>
        /// 验证类型：DNS_AUTO = 自动DNS验证（仅支持在腾讯云解析且解析状态正常的域名使用该验证类型），DNS = 手动DNS验证，FILE = 文件验证。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidType")]
        public string ValidType{ get; set; }

        /// <summary>
        /// 类型，默认 original。可选项：original = 原证书 CSR，upload = 手动上传，online = 在线生成。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CsrType")]
        public string CsrType{ get; set; }

        /// <summary>
        /// CSR 内容，手动上传的时候需要。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CsrContent")]
        public string CsrContent{ get; set; }

        /// <summary>
        /// KEY 密码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CsrkeyPassword")]
        public string CsrkeyPassword{ get; set; }

        /// <summary>
        /// 重颁发原因。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// CSR加密方式，可选：RSA、ECC、SM2
        /// （CsrType为Online才可选）， 默认为RSA
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertCSREncryptAlgo")]
        public string CertCSREncryptAlgo{ get; set; }

        /// <summary>
        /// CSR加密参数，CsrEncryptAlgo为RSA时， 可选2048、4096等默认为2048；CsrEncryptAlgo为ECC时，可选prime256v1，secp384r1等，默认为prime256v1; 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertCSRKeyParameter")]
        public string CertCSRKeyParameter{ get; set; }

        /// <summary>
        /// 签名算法
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignAlgo")]
        public string SignAlgo{ get; set; }

        /// <summary>
        /// 是否使用交叉根证书，默认为true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseCrossSignRoot")]
        public bool? UseCrossSignRoot{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CertificateId", this.CertificateId);
            this.SetParamSimple(map, prefix + "ValidType", this.ValidType);
            this.SetParamSimple(map, prefix + "CsrType", this.CsrType);
            this.SetParamSimple(map, prefix + "CsrContent", this.CsrContent);
            this.SetParamSimple(map, prefix + "CsrkeyPassword", this.CsrkeyPassword);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamSimple(map, prefix + "CertCSREncryptAlgo", this.CertCSREncryptAlgo);
            this.SetParamSimple(map, prefix + "CertCSRKeyParameter", this.CertCSRKeyParameter);
            this.SetParamSimple(map, prefix + "SignAlgo", this.SignAlgo);
            this.SetParamSimple(map, prefix + "UseCrossSignRoot", this.UseCrossSignRoot);
        }
    }
}

