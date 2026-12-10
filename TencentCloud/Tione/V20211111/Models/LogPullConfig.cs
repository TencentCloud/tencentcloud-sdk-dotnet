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

    public class LogPullConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>拉取方式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PullMode")]
        public string PullMode{ get; set; }

        /// <summary>
        /// <p>跨账号拉取配置 【后端校验】 PullMode == <code>CROSS_ACCOUNT</code> 时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossAccountConfig")]
        public CrossAccountConfig CrossAccountConfig{ get; set; }

        /// <summary>
        /// <p>日志时间范围起始，RFC3339 格式，如 <code>2026-04-01T10:00:00+08:00</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStartTime")]
        public string LogStartTime{ get; set; }

        /// <summary>
        /// <p>日志时间范围结束，RFC3339 格式，如 <code>2026-04-01T11:00:00+08:00</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogEndTime")]
        public string LogEndTime{ get; set; }

        /// <summary>
        /// <p>筛选条件，JSON 格式的字符串，用于过滤需要拉取的日志</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterQuery")]
        public string FilterQuery{ get; set; }

        /// <summary>
        /// <p>日志集 ID（CLS LogSet）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogSetId")]
        public string LogSetId{ get; set; }

        /// <summary>
        /// <p>日志主题 ID（CLS LogTopic）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogTopicId")]
        public string LogTopicId{ get; set; }

        /// <summary>
        /// <p>拉取到的日志总条数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogTotalNumber")]
        public string LogTotalNumber{ get; set; }

        /// <summary>
        /// <p>CLS 日志所在地域（如 &#39;ap-guangzhou&#39; 广州、&#39;ap-shanghai&#39; 上海）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PullMode", this.PullMode);
            this.SetParamObj(map, prefix + "CrossAccountConfig.", this.CrossAccountConfig);
            this.SetParamSimple(map, prefix + "LogStartTime", this.LogStartTime);
            this.SetParamSimple(map, prefix + "LogEndTime", this.LogEndTime);
            this.SetParamSimple(map, prefix + "FilterQuery", this.FilterQuery);
            this.SetParamSimple(map, prefix + "LogSetId", this.LogSetId);
            this.SetParamSimple(map, prefix + "LogTopicId", this.LogTopicId);
            this.SetParamSimple(map, prefix + "LogTotalNumber", this.LogTotalNumber);
            this.SetParamSimple(map, prefix + "Region", this.Region);
        }
    }
}

