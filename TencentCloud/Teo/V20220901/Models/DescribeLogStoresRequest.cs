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

    public class DescribeLogStoresRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>站点 ID 集合。最多传入 100 个站点 ID，若需查询腾讯云主账号下所有站点数据，请用 <code>["*"]</code> 代替，查询账号级别数据需具备本接口全部站点资源权限。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneIds")]
        public string[] ZoneIds{ get; set; }

        /// <summary>
        /// <p>过滤条件，Filters.Values 的上限为 20。详细的过滤条件如下：</p><ul><li>log-store-id：按日志库 ID 过滤；</li><li>area：按数据区域过滤，取值有： <ol>mainland：中国大陆;</ol><ol>overseas：全球（不含中国大陆）；</ol></li><li>log-type：按日志类型过滤，取值有： <ol>l7-access-logs：七层访问日志；</ol><ol>web-attack：托管规则日志。</ol></li></ul><p></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public AdvancedFilter[] Filters{ get; set; }

        /// <summary>
        /// <p>分页查询限制数目，默认值：20，最大值 100。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>分页查询偏移量，默认为 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "ZoneIds.", this.ZoneIds);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
        }
    }
}

