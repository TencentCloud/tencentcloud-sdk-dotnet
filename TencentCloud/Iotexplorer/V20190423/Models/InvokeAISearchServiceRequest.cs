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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class InvokeAISearchServiceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>产品ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public string ProductId{ get; set; }

        /// <summary>
        /// <p>设备名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// <p>用户输入的自然语言检索文本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Query")]
        public string Query{ get; set; }

        /// <summary>
        /// <p>是否需要返回搜索结果的总结文本</p><p>枚举值：</p><ul><li>true： 返回搜索结果总结（默认）</li><li>false： 不返回搜索结果总结</li></ul><p>默认值：true</p><p>开启该功能会略微增大响应时延</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSummary")]
        public bool? EnableSummary{ get; set; }

        /// <summary>
        /// <p>搜索结果总结的语言类型</p><p>枚举值：</p><ul><li>zh-CN： 简体中文</li><li>en-US： 英语</li><li>id-ID： 印度尼西亚语</li><li>th-TH： 泰语</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SummaryLang")]
        public string SummaryLang{ get; set; }

        /// <summary>
        /// <p>搜索模式</p><p>枚举值：</p><ul><li>1： 高级搜索（默认）</li><li>2： 快速搜索（响应速度更快，但精度低于高级搜索）</li></ul><p>默认值：1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchMode")]
        public long? SearchMode{ get; set; }

        /// <summary>
        /// <p>时区</p><p>参数格式：填写符合 IANA 标准的时区，例如：Asia/Shanghai、Asia/Bangkok</p><p>默认值：Asia/Shanghai</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeZone")]
        public string TimeZone{ get; set; }

        /// <summary>
        /// <p>搜索范围的开始时间 UNIX 时间戳</p><p>单位：毫秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTimeMs")]
        public long? StartTimeMs{ get; set; }

        /// <summary>
        /// <p>搜索范围的结束时间 UNIX 时间戳</p><p>单位：毫秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTimeMs")]
        public long? EndTimeMs{ get; set; }

        /// <summary>
        /// <p>搜索结果的排序方式</p><p>枚举值：</p><ul><li>CORRELATION： 按相关性（默认）</li><li>TIME_ASC： 按时间升序</li><li>TIME_DESC： 按时间降序</li></ul><p>默认值：CORRELATION</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// <p>最终输出的结果条数</p><p>非语义类型的检索意图（例如仅时间条件的 Query “昨天的视频”），最多返回 1000 条；语义类型的检索意图，最多返回 100 条。设置 Limit 不影响搜索结果总结中体现的实际检索到的结果数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>是否输出原始任务信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WithTaskInfo")]
        public bool? WithTaskInfo{ get; set; }

        /// <summary>
        /// <p>通道ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public ulong? ChannelId{ get; set; }

        /// <summary>
        /// <p>向量搜索的相似度搜索半径</p><p>此参数已废弃</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VectorSearchRadius")]
        public float? VectorSearchRadius{ get; set; }

        /// <summary>
        /// <p>指定向量搜索最相似的 Top K</p><p>此参数已废弃</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VectorSearchTopK")]
        public long? VectorSearchTopK{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductId", this.ProductId);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "Query", this.Query);
            this.SetParamSimple(map, prefix + "EnableSummary", this.EnableSummary);
            this.SetParamSimple(map, prefix + "SummaryLang", this.SummaryLang);
            this.SetParamSimple(map, prefix + "SearchMode", this.SearchMode);
            this.SetParamSimple(map, prefix + "TimeZone", this.TimeZone);
            this.SetParamSimple(map, prefix + "StartTimeMs", this.StartTimeMs);
            this.SetParamSimple(map, prefix + "EndTimeMs", this.EndTimeMs);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "WithTaskInfo", this.WithTaskInfo);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "VectorSearchRadius", this.VectorSearchRadius);
            this.SetParamSimple(map, prefix + "VectorSearchTopK", this.VectorSearchTopK);
        }
    }
}

