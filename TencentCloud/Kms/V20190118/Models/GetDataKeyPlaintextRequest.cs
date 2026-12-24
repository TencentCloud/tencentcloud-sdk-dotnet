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

namespace TencentCloud.Kms.V20190118.Models
{
    using System.Collections.Generic;

    public class GetDataKeyPlaintextRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据密钥的唯一标志符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataKeyId")]
        public string DataKeyId{ get; set; }

        /// <summary>
        /// <p>PEM 格式公钥字符串，如果是ML-KEM算法的公钥则为原始 ML-KEM 公钥字节的 RFC 4648 标准 Base64，支持 RSA2048，RSA3072，RSA4096 ，ML_KEM_768，ML_KEM_1024 和 SM2 公钥，用于对返回数据中的 Plaintext 值进行加密。若为空，则不对 Plaintext 值加密。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionPublicKey")]
        public string EncryptionPublicKey{ get; set; }

        /// <summary>
        /// <p>非对称加密算法，配合 EncryptionPublicKey 对返回数据进行加密。目前支持：SM2（以 C1C3C2 格式返回密文），SM2_C1C3C2_ASN1 （以 C1C3C2 ASN1 格式返回密文），RSAES_PKCS1_V1_5，RSAES_OAEP_SHA_1，RSAES_OAEP_SHA_256，ML_KEM_768，ML_KEM_1024。若为空，则默认为 SM2。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionAlgorithm")]
        public string EncryptionAlgorithm{ get; set; }

        /// <summary>
        /// <p>密钥派生算法，只对ML-KEM算法场景有效，可选；仅支持 HKDF-SHA256，未指定时默认使用该算法。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KemKdf")]
        public string KemKdf{ get; set; }

        /// <summary>
        /// <p>保护数据密钥的算法，只对ML-KEM算法场景有效，可选 AES_256_GCM 或 SM4_GCM；未指定时默认 AES_256_GCM。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DekWrapAlgorithm")]
        public string DekWrapAlgorithm{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DataKeyId", this.DataKeyId);
            this.SetParamSimple(map, prefix + "EncryptionPublicKey", this.EncryptionPublicKey);
            this.SetParamSimple(map, prefix + "EncryptionAlgorithm", this.EncryptionAlgorithm);
            this.SetParamSimple(map, prefix + "KemKdf", this.KemKdf);
            this.SetParamSimple(map, prefix + "DekWrapAlgorithm", this.DekWrapAlgorithm);
        }
    }
}

