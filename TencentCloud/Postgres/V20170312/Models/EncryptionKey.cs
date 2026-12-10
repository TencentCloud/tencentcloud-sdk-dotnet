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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class EncryptionKey : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// KMS实例加密的KeyId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyId")]
        public string KeyId{ get; set; }

        /// <summary>
        /// KMS实例加密Key的别名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyAlias")]
        public string KeyAlias{ get; set; }

        /// <summary>
        /// 实例加密密钥DEK的密文。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DEKCipherTextBlob")]
        public string DEKCipherTextBlob{ get; set; }

        /// <summary>
        /// 密钥是否启用，1-启用， 0-未启用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsEnabled")]
        public long? IsEnabled{ get; set; }

        /// <summary>
        /// KMS密钥所在地域。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyRegion")]
        public string KeyRegion{ get; set; }

        /// <summary>
        /// DEK密钥创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 密钥所在的KMS服务集群Id，为空表示密钥在默认的KMS集群中，不为空表示在指定的KMS服务集群中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KMSClusterId")]
        public string KMSClusterId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KeyId", this.KeyId);
            this.SetParamSimple(map, prefix + "KeyAlias", this.KeyAlias);
            this.SetParamSimple(map, prefix + "DEKCipherTextBlob", this.DEKCipherTextBlob);
            this.SetParamSimple(map, prefix + "IsEnabled", this.IsEnabled);
            this.SetParamSimple(map, prefix + "KeyRegion", this.KeyRegion);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "KMSClusterId", this.KMSClusterId);
        }
    }
}

