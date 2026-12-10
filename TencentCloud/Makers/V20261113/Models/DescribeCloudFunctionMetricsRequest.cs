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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class DescribeCloudFunctionMetricsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Makers 站点 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>开始时间，带显式时区的严格 ISO 8601（Z 或 ±HH:mm）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>结束时间，格式同 StartTime</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>聚合粒度：5min（跨度 ≤ 3 天）、hour（≤ 8 天）、day（≤ 32 天）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Interval")]
        public string Interval{ get; set; }

        /// <summary>
        /// <p>非空指标列表：request_count、duration、mem_usage、mem_duration、status_code、path_top、error_rate</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metrics")]
        public string[] Metrics{ get; set; }

        /// <summary>
        /// <p>项目 ID，按单项目过滤</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>项目类型：cloud_function、agent</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectType")]
        public string ProjectType{ get; set; }

        /// <summary>
        /// <p>部署环境 slug（大小写敏感）：Production、Preview</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Env")]
        public string Env{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Interval", this.Interval);
            this.SetParamArraySimple(map, prefix + "Metrics.", this.Metrics);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "ProjectType", this.ProjectType);
            this.SetParamSimple(map, prefix + "Env", this.Env);
        }
    }
}

