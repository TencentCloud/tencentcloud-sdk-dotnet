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

    public class GenerateDataKeyResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>CMK的全局唯一标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyId")]
        public string KeyId{ get; set; }

        /// <summary>
        /// <p>若调用时未提供 EncryptionPublicKey，该字段值为生成的数据密钥 DataKey 的 Base64 编码的明文，需进行 Base64 解码以获取 DataKey 明文；若调用时提供了RSA或者SM2的 EncryptionPublicKey，则该字段值为使用 EncryptionPublicKey 公钥进行非对称加密后的 Base64 编码的密文。需在 Base64 解码后，使用用户上传的公钥对应的私钥进行进一步解密，以获取 DataKey 明文；如果EncryptionPublicKey 是 ML-KEM 算法公钥，客户端须先执行标准 Base64 解码，并按以下格式拆分：<br>wrapped   = Base64Decode(Plaintext)<br>wrapped   = nonce[12] || ciphertext || tag[16]<br>nonce       = wrapped[0:12]<br>ciphertext = wrapped[12:-16]<br>tag            = wrapped[-16:]</p><p>最后使用 KemKdf 派生的 KEK（派生方法详见KemKdf字段描述）和计算的 AAD （派生方法详见DekWrapAlgorithm字段描述中AAD计算方法）执行认证解密：<br>DEK = GCM-Decrypt(<br>    algorithm  = AES-256 或 SM4,<br>    key        = KEK,<br>    nonce      = nonce,<br>    ciphertext = ciphertext,<br>    tag        = tag,<br>    aad        = AAD<br>)<br>AES-GCM 和 SM4-GCM 均不使用填充。认证失败时必须终止处理，不得忽略 AAD 重试或使用未认证的输出。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Plaintext")]
        public string Plaintext{ get; set; }

        /// <summary>
        /// <p>数据密钥DataKey加密后的密文，用户需要自行保存该密文，KMS不托管用户的数据密钥。可以通过Decrypt接口从CiphertextBlob中获取数据密钥DataKey明文</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CiphertextBlob")]
        public string CiphertextBlob{ get; set; }

        /// <summary>
        /// <p>DataKey的全局唯一标识,当KMS托管数据密钥时返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataKeyId")]
        public string DataKeyId{ get; set; }

        /// <summary>
        /// <p>标签操作的返回码. 0: 成功；1: 内部错误；2: 业务处理错误</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagCode")]
        public ulong? TagCode{ get; set; }

        /// <summary>
        /// <p>标签操作的返回信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagMsg")]
        public string TagMsg{ get; set; }

        /// <summary>
        /// <p>ML-KEM 封装密文的 Base64 编码，用于接收方解封装共享密钥。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KemCiphertext")]
        public string KemCiphertext{ get; set; }

        /// <summary>
        /// <p>实际使用的 ML-KEM 算法（ML_KEM_768 或 ML_KEM_1024）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KemAlgorithm")]
        public string KemAlgorithm{ get; set; }

        /// <summary>
        /// <p>实际用于加密数据密钥的算法（AES_256_GCM 或 SM4_GCM）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DekWrapAlgorithm")]
        public string DekWrapAlgorithm{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KeyId", this.KeyId);
            this.SetParamSimple(map, prefix + "Plaintext", this.Plaintext);
            this.SetParamSimple(map, prefix + "CiphertextBlob", this.CiphertextBlob);
            this.SetParamSimple(map, prefix + "DataKeyId", this.DataKeyId);
            this.SetParamSimple(map, prefix + "TagCode", this.TagCode);
            this.SetParamSimple(map, prefix + "TagMsg", this.TagMsg);
            this.SetParamSimple(map, prefix + "KemCiphertext", this.KemCiphertext);
            this.SetParamSimple(map, prefix + "KemAlgorithm", this.KemAlgorithm);
            this.SetParamSimple(map, prefix + "DekWrapAlgorithm", this.DekWrapAlgorithm);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

