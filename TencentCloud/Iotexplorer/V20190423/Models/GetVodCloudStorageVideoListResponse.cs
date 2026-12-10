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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class GetVodCloudStorageVideoListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>播放器使用的 VOD 子应用 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VodAppId")]
        public string VodAppId{ get; set; }

        /// <summary>
        /// <p>视频列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoList")]
        public VideoList[] VideoList{ get; set; }

        /// <summary>
        /// <p>是否已拉完</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Listover")]
        public bool? Listover{ get; set; }

        /// <summary>
        /// <p>下一页游标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Context")]
        public string Context{ get; set; }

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
            this.SetParamSimple(map, prefix + "VodAppId", this.VodAppId);
            this.SetParamArrayObj(map, prefix + "VideoList.", this.VideoList);
            this.SetParamSimple(map, prefix + "Listover", this.Listover);
            this.SetParamSimple(map, prefix + "Context", this.Context);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

