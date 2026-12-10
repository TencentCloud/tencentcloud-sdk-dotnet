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

    public class DescribeAccessHistogramRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>老版本查询的日志主题ID，新版本传空字符串即可</p><p>可通过查询日志主题列表接口 DescribeTopics 获取或在控制台查看</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// <p>要查询的日志的起始时间，Unix时间戳，单位ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("From")]
        public long? From{ get; set; }

        /// <summary>
        /// <p>要查询的日志的结束时间，Unix时间戳，单位ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("To")]
        public long? To{ get; set; }

        /// <summary>
        /// <p>查询语句，语句长度最大为4096</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Query")]
        public string Query{ get; set; }

        /// <summary>
        /// <p>柱状图间隔时间差，单位ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Interval")]
        public long? Interval{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "From", this.From);
            this.SetParamSimple(map, prefix + "To", this.To);
            this.SetParamSimple(map, prefix + "Query", this.Query);
            this.SetParamSimple(map, prefix + "Interval", this.Interval);
        }
    }
}

