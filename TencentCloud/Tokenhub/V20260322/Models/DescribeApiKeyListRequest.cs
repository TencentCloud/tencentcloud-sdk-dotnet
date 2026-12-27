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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class DescribeApiKeyListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>平台类型。当前支持填值：maas</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public string Platform{ get; set; }

        /// <summary>
        /// <p>返回数量，默认为 20，最大值为 100。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>偏移量，默认为 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>过滤条件列表。支持的过滤字段：apikeyId（API 密钥 ID）、apiKeyName（名称）、platform（平台类型）、status（状态）、bindType（绑定类型）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public RequestFilter[] Filters{ get; set; }

        /// <summary>
        /// <p>排序条件列表。支持的排序字段：apiKeyName</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sorts")]
        public RequestSort[] Sorts{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamArrayObj(map, prefix + "Sorts.", this.Sorts);
        }
    }
}

