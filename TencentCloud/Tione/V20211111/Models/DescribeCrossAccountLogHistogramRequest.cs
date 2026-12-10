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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class DescribeCrossAccountLogHistogramRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 跨账号 CLS 拉取公共配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public UserLogConfig Config{ get; set; }

        /// <summary>
        /// 要查询的日志的起始时间，Unix 时间戳，单位 ms
        /// </summary>
        [Newtonsoft.Json.JsonProperty("From")]
        public long? From{ get; set; }

        /// <summary>
        /// 要查询的日志的结束时间，Unix 时间戳，单位 ms
        /// </summary>
        [Newtonsoft.Json.JsonProperty("To")]
        public long? To{ get; set; }

        /// <summary>
        /// 检索分析语句
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Query")]
        public string Query{ get; set; }

        /// <summary>
        /// 要查询的日志主题 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// 时间间隔，单位 ms，限制 (To-From)/Interval <= 200
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Interval")]
        public long? Interval{ get; set; }

        /// <summary>
        /// 检索语法规则，0:Lucene，1:CQL（默认 0）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyntaxRule")]
        public ulong? SyntaxRule{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Config.", this.Config);
            this.SetParamSimple(map, prefix + "From", this.From);
            this.SetParamSimple(map, prefix + "To", this.To);
            this.SetParamSimple(map, prefix + "Query", this.Query);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "Interval", this.Interval);
            this.SetParamSimple(map, prefix + "SyntaxRule", this.SyntaxRule);
        }
    }
}

