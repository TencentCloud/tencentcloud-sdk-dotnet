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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class DescribePlatformMiddlewareTokenResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>腾讯云 COS 桶。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bucket")]
        public string Bucket{ get; set; }

        /// <summary>
        /// <p>腾讯云 COS 地域。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>实际上传路径，调用ModifyPlatformMiddleware时传入。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceKey")]
        public string SourceKey{ get; set; }

        /// <summary>
        /// <p>腾讯云 COS 桶临时密钥ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TmpSecretId")]
        public string TmpSecretId{ get; set; }

        /// <summary>
        /// <p>腾讯云 COS 桶临时密钥Key。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TmpSecretKey")]
        public string TmpSecretKey{ get; set; }

        /// <summary>
        /// <p>腾讯云 COS Token。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionToken")]
        public string SessionToken{ get; set; }

        /// <summary>
        /// <p>临时秘钥过期时间戳。</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiredTime")]
        public ulong? ExpiredTime{ get; set; }

        /// <summary>
        /// <p>可上传最大文件大小。</p><p>单位：字节</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxFileSizeBytes")]
        public ulong? MaxFileSizeBytes{ get; set; }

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
            this.SetParamSimple(map, prefix + "Bucket", this.Bucket);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "SourceKey", this.SourceKey);
            this.SetParamSimple(map, prefix + "TmpSecretId", this.TmpSecretId);
            this.SetParamSimple(map, prefix + "TmpSecretKey", this.TmpSecretKey);
            this.SetParamSimple(map, prefix + "SessionToken", this.SessionToken);
            this.SetParamSimple(map, prefix + "ExpiredTime", this.ExpiredTime);
            this.SetParamSimple(map, prefix + "MaxFileSizeBytes", this.MaxFileSizeBytes);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

