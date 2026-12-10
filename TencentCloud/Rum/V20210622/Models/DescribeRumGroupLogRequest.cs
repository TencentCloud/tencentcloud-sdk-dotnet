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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class DescribeRumGroupLogRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>排序方式  desc  asc（必填）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBy")]
        public string OrderBy{ get; set; }

        /// <summary>
        /// <p>查询开始时间（必填）。</p><p>参数格式：支持旧 Unix 毫秒字符串或新 RFC3339（需带时区）。</p><p>入参限制：RFC3339 最多 3 位小数秒，须对应非负毫秒。</p><p>等价时间范围的查询结果和返回字段一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>单次查询返回的原始日志条数，最大值为100（必填）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>页数，第几页（注意：该字段已废弃！）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public long? Page{ get; set; }

        /// <summary>
        /// <p>查询语句，参考控制台请求参数，语句长度最大为4096（必填）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Query")]
        public string Query{ get; set; }

        /// <summary>
        /// <p>查询结束时间（必填）。</p><p>参数格式：支持旧 Unix 毫秒字符串或新 RFC3339（需带时区）。</p><p>入参限制：RFC3339 最多 3 位小数秒，须对应非负毫秒。</p><p>等价时间范围的查询结果和返回字段一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>项目ID（必填）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// <p>聚合字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupField")]
        public string GroupField{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OrderBy", this.OrderBy);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Page", this.Page);
            this.SetParamSimple(map, prefix + "Query", this.Query);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "GroupField", this.GroupField);
        }
    }
}

