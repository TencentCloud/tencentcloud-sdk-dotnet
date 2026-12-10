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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class DescribeApiSecEventListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 是否查询数量，默认不查询，为true则进行查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedTotalCount")]
        public bool? NeedTotalCount{ get; set; }

        /// <summary>
        /// 过滤条件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public ApiDataFilter[] Filters{ get; set; }

        /// <summary>
        /// 查询当前的页
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageIndex")]
        public ulong? PageIndex{ get; set; }

        /// <summary>
        /// 每一页显示多少条数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public ulong? PageSize{ get; set; }

        /// <summary>
        /// 排序，第一个元素为排序的key，第二个元素为排序规则，其中1 为升序排列，而-1 是用于降序排列
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public string[] Sort{ get; set; }

        /// <summary>
        /// 查询开始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTs")]
        public ulong? StartTs{ get; set; }

        /// <summary>
        /// 查询结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTs")]
        public ulong? EndTs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "NeedTotalCount", this.NeedTotalCount);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "PageIndex", this.PageIndex);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamArraySimple(map, prefix + "Sort.", this.Sort);
            this.SetParamSimple(map, prefix + "StartTs", this.StartTs);
            this.SetParamSimple(map, prefix + "EndTs", this.EndTs);
        }
    }
}

