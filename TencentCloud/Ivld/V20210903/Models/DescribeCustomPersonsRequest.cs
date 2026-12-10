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

namespace TencentCloud.Ivld.V20210903.Models
{
    using System.Collections.Generic;

    public class DescribeCustomPersonsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 分页序号，从1开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// 分页数据行数，最多50
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// 排序信息，默认倒序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortBy")]
        public SortBy SortBy{ get; set; }

        /// <summary>
        /// 自定义人物过滤条件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public CustomPersonFilter Filter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamObj(map, prefix + "SortBy.", this.SortBy);
            this.SetParamObj(map, prefix + "Filter.", this.Filter);
        }
    }
}

