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

    public class EncryptByWhiteBoxRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 白盒密钥的全局唯一标识符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyId")]
        public string KeyId{ get; set; }

        /// <summary>
        /// 待加密的文本， base64编码，文本的原始长度最大不超过4KB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlainText")]
        public string PlainText{ get; set; }

        /// <summary>
        /// 初始化向量，大小为 16 Bytes，加密算法会使用到, base64编码；如果不传，则由后端服务随机生成。用户需要自行保存该值，作为解密的参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitializationVector")]
        public string InitializationVector{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KeyId", this.KeyId);
            this.SetParamSimple(map, prefix + "PlainText", this.PlainText);
            this.SetParamSimple(map, prefix + "InitializationVector", this.InitializationVector);
        }
    }
}

