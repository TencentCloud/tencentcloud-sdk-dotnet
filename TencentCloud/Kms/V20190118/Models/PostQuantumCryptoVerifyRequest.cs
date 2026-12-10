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

    public class PostQuantumCryptoVerifyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 密钥的唯一标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyId")]
        public string KeyId{ get; set; }

        /// <summary>
        /// 签名值，通过调用KMS PostQuantumCryptoSign签名接口生成
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignatureValue")]
        public string SignatureValue{ get; set; }

        /// <summary>
        /// Base64 编码的消息原文，消息原文的长度（Base64编码前的长度）不超过4096字节。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KeyId", this.KeyId);
            this.SetParamSimple(map, prefix + "SignatureValue", this.SignatureValue);
            this.SetParamSimple(map, prefix + "Message", this.Message);
        }
    }
}

