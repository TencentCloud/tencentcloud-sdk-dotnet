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

namespace TencentCloud.Gs.V20191118.Models
{
    using System.Collections.Generic;

    public class S3Options : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 存储节点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPoint")]
        public string EndPoint{ get; set; }

        /// <summary>
        /// 存储桶
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bucket")]
        public string Bucket{ get; set; }

        /// <summary>
        /// 密钥 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyId")]
        public string AccessKeyId{ get; set; }

        /// <summary>
        /// 密钥 Key
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretAccessKey")]
        public string SecretAccessKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EndPoint", this.EndPoint);
            this.SetParamSimple(map, prefix + "Bucket", this.Bucket);
            this.SetParamSimple(map, prefix + "AccessKeyId", this.AccessKeyId);
            this.SetParamSimple(map, prefix + "SecretAccessKey", this.SecretAccessKey);
        }
    }
}

