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

namespace TencentCloud.Apigateway.V20180808.Models
{
    using System.Collections.Generic;

    public class ApiKey : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 创建的 API 密钥 ID 。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyId")]
        public string AccessKeyId{ get; set; }

        /// <summary>
        /// 创建的 API 密钥 Key。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeySecret")]
        public string AccessKeySecret{ get; set; }

        /// <summary>
        /// 密钥类型，auto 或者 manual。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyType")]
        public string AccessKeyType{ get; set; }

        /// <summary>
        /// 用户自定义密钥名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// 最后一次修改时间。按照 ISO8601 标准表示，并且使用 UTC 时间。格式为：YYYY-MM-DDThh:mm:ssZ。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedTime")]
        public string ModifiedTime{ get; set; }

        /// <summary>
        /// 密钥状态。0表示禁用，1表示启用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 创建时间。按照 ISO8601 标准表示，并且使用 UTC 时间。格式为：YYYY-MM-DDThh:mm:ssZ。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// 标签
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AccessKeyId", this.AccessKeyId);
            this.SetParamSimple(map, prefix + "AccessKeySecret", this.AccessKeySecret);
            this.SetParamSimple(map, prefix + "AccessKeyType", this.AccessKeyType);
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "ModifiedTime", this.ModifiedTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

