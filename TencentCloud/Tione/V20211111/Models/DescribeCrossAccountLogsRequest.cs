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

    public class DescribeCrossAccountLogsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 跨账号 CLS 拉取公共配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public UserLogConfig Config{ get; set; }

        /// <summary>
        /// 要检索分析的日志的起始时间，Unix 时间戳（毫秒）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("From")]
        public long? From{ get; set; }

        /// <summary>
        /// 要检索分析的日志的结束时间，Unix 时间戳（毫秒）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("To")]
        public long? To{ get; set; }

        /// <summary>
        /// 检索分析语句，最大长度 12KB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryString")]
        public string QueryString{ get; set; }

        /// <summary>
        /// 检索语法规则，0:Lucene，1:CQL（默认 1）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuerySyntax")]
        public ulong? QuerySyntax{ get; set; }

        /// <summary>
        /// 单个日志主题 ID（与 Topics 二选一）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// 多日志主题列表（与 TopicId 二选一），最大 50 个
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Topics")]
        public ClsMultiTopicSearchInformation[] Topics{ get; set; }

        /// <summary>
        /// 原始日志按时间排序返回，asc/desc，默认 desc
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public string Sort{ get; set; }

        /// <summary>
        /// 单次查询返回的原始日志条数，默认 100，最大 1000
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 查询原始日志的偏移量，默认 0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 透传上次接口返回的 Context 值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Context")]
        public string Context{ get; set; }

        /// <summary>
        /// 统计分析采样率，默认 1（不采样）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SamplingRate")]
        public float? SamplingRate{ get; set; }

        /// <summary>
        /// true 使用新的检索结果返回方式（AnalysisRecords/Columns）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseNewAnalysis")]
        public bool? UseNewAnalysis{ get; set; }

        /// <summary>
        /// 是否高亮符合检索条件的关键词
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLight")]
        public bool? HighLight{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Config.", this.Config);
            this.SetParamSimple(map, prefix + "From", this.From);
            this.SetParamSimple(map, prefix + "To", this.To);
            this.SetParamSimple(map, prefix + "QueryString", this.QueryString);
            this.SetParamSimple(map, prefix + "QuerySyntax", this.QuerySyntax);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamArrayObj(map, prefix + "Topics.", this.Topics);
            this.SetParamSimple(map, prefix + "Sort", this.Sort);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Context", this.Context);
            this.SetParamSimple(map, prefix + "SamplingRate", this.SamplingRate);
            this.SetParamSimple(map, prefix + "UseNewAnalysis", this.UseNewAnalysis);
            this.SetParamSimple(map, prefix + "HighLight", this.HighLight);
        }
    }
}

