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

namespace TencentCloud.Iotvideo.V20211125.Models
{
    using System.Collections.Generic;

    public class CreateCOSCredentialsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// COS存储桶名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageBucket")]
        public string StorageBucket{ get; set; }

        /// <summary>
        /// COS存储桶区域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageRegion")]
        public string StorageRegion{ get; set; }

        /// <summary>
        /// COS存储桶路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoragePath")]
        public string StoragePath{ get; set; }

        /// <summary>
        /// COS上传用的SecretID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretID")]
        public string SecretID{ get; set; }

        /// <summary>
        /// COS上传用的SecretKey
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKey")]
        public string SecretKey{ get; set; }

        /// <summary>
        /// COS上传用的Token
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Token")]
        public string Token{ get; set; }

        /// <summary>
        /// 密钥信息过期时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiredTime")]
        public ulong? ExpiredTime{ get; set; }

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
            this.SetParamSimple(map, prefix + "StorageBucket", this.StorageBucket);
            this.SetParamSimple(map, prefix + "StorageRegion", this.StorageRegion);
            this.SetParamSimple(map, prefix + "StoragePath", this.StoragePath);
            this.SetParamSimple(map, prefix + "SecretID", this.SecretID);
            this.SetParamSimple(map, prefix + "SecretKey", this.SecretKey);
            this.SetParamSimple(map, prefix + "Token", this.Token);
            this.SetParamSimple(map, prefix + "ExpiredTime", this.ExpiredTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

