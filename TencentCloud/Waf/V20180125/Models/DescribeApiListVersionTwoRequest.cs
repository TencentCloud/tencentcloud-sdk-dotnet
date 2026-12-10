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

    public class DescribeApiListVersionTwoRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 页面索引，第几页
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageIndex")]
        public long? PageIndex{ get; set; }

        /// <summary>
        /// 页面大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// 过滤条件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public ApiDataFilter[] Filters{ get; set; }

        /// <summary>
        /// 排序方法，1 升序，-1 降序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public string[] Sort{ get; set; }

        /// <summary>
        /// 是否进行总数查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedTotalCount")]
        public bool? NeedTotalCount{ get; set; }

        /// <summary>
        /// 查询开始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTs")]
        public long? StartTs{ get; set; }

        /// <summary>
        /// 查询结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTs")]
        public long? EndTs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "PageIndex", this.PageIndex);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamArraySimple(map, prefix + "Sort.", this.Sort);
            this.SetParamSimple(map, prefix + "NeedTotalCount", this.NeedTotalCount);
            this.SetParamSimple(map, prefix + "StartTs", this.StartTs);
            this.SetParamSimple(map, prefix + "EndTs", this.EndTs);
        }
    }
}

