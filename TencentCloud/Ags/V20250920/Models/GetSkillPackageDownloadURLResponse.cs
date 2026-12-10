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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class GetSkillPackageDownloadURLResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>COS GET 预签名 URL；带 response-content-disposition；默认 TTL 5 分钟；bearer 凭证禁止持久化。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownloadURL")]
        public string DownloadURL{ get; set; }

        /// <summary>
        /// <p>URL 过期时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>服务端记录的 SHA-256；下载后应本地自检。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SHA256")]
        public string SHA256{ get; set; }

        /// <summary>
        /// <p>解析出的 Version ID（Stable Version）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResolvedVersionId")]
        public string ResolvedVersionId{ get; set; }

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
            this.SetParamSimple(map, prefix + "DownloadURL", this.DownloadURL);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "SHA256", this.SHA256);
            this.SetParamSimple(map, prefix + "ResolvedVersionId", this.ResolvedVersionId);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

