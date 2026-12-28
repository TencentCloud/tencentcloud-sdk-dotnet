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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class DescribeConfigGroupVersionDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>版本信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigGroupVersionInfo")]
        public ConfigGroupVersionInfo ConfigGroupVersionInfo{ get; set; }

        /// <summary>
        /// <p>版本文件的内容，仅当版本文件大小不超过 10 MB 时返回；超过 10 MB 时本参数为空，请通过出参 ContentDownloadUrl 返回的下载链接获取。以 JSON 格式返回，详情可参考 <a href="https://cloud.tencent.com/document/product/1552/125342">配置组语法说明</a>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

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
            this.SetParamObj(map, prefix + "ConfigGroupVersionInfo.", this.ConfigGroupVersionInfo);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

