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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class DescribeCloudBaseBuildServiceResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 上传url
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UploadUrl")]
        public string UploadUrl{ get; set; }

        /// <summary>
        /// 上传header
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UploadHeaders")]
        public KVPair[] UploadHeaders{ get; set; }

        /// <summary>
        /// 包名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageName")]
        public string PackageName{ get; set; }

        /// <summary>
        /// 包版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageVersion")]
        public string PackageVersion{ get; set; }

        /// <summary>
        /// 下载链接
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownloadUrl")]
        public string DownloadUrl{ get; set; }

        /// <summary>
        /// 下载Httpheader
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownloadHeaders")]
        public KVPair[] DownloadHeaders{ get; set; }

        /// <summary>
        /// 下载链接是否过期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutDate")]
        public bool? OutDate{ get; set; }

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
            this.SetParamSimple(map, prefix + "UploadUrl", this.UploadUrl);
            this.SetParamArrayObj(map, prefix + "UploadHeaders.", this.UploadHeaders);
            this.SetParamSimple(map, prefix + "PackageName", this.PackageName);
            this.SetParamSimple(map, prefix + "PackageVersion", this.PackageVersion);
            this.SetParamSimple(map, prefix + "DownloadUrl", this.DownloadUrl);
            this.SetParamArrayObj(map, prefix + "DownloadHeaders.", this.DownloadHeaders);
            this.SetParamSimple(map, prefix + "OutDate", this.OutDate);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

