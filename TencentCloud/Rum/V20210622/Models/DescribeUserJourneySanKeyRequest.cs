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

    public class DescribeUserJourneySanKeyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>应用id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// <p>结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// <p>平台</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public string Platform{ get; set; }

        /// <summary>
        /// <p>过滤条件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public string Filters{ get; set; }

        /// <summary>
        /// <p>每一步骤的数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopPagesPerStep")]
        public long? TopPagesPerStep{ get; set; }

        /// <summary>
        /// <p>每一个节点最小的会话数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinSessionThreshold")]
        public long? MinSessionThreshold{ get; set; }

        /// <summary>
        /// <p>开始页面</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartPage")]
        public string StartPage{ get; set; }

        /// <summary>
        /// <p>结束页面</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPage")]
        public string EndPage{ get; set; }

        /// <summary>
        /// <p>是否有挣扎事件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasStruggle")]
        public bool? HasStruggle{ get; set; }

        /// <summary>
        /// <p>是否仅返回全局统计数据</p><p>枚举值：</p><ul><li>true： 不返回节点、连线及步骤明细</li><li>false： 返回全量数据</li></ul><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatsOnly")]
        public bool? StatsOnly{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
            this.SetParamSimple(map, prefix + "Filters", this.Filters);
            this.SetParamSimple(map, prefix + "TopPagesPerStep", this.TopPagesPerStep);
            this.SetParamSimple(map, prefix + "MinSessionThreshold", this.MinSessionThreshold);
            this.SetParamSimple(map, prefix + "StartPage", this.StartPage);
            this.SetParamSimple(map, prefix + "EndPage", this.EndPage);
            this.SetParamSimple(map, prefix + "HasStruggle", this.HasStruggle);
            this.SetParamSimple(map, prefix + "StatsOnly", this.StatsOnly);
        }
    }
}

