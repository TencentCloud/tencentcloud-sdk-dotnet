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

    public class PerformanceStageMetrics : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>并发数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Concurrency")]
        public ulong? Concurrency{ get; set; }

        /// <summary>
        /// <p>评测配置并发阶段下标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StageIndex")]
        public ulong? StageIndex{ get; set; }

        /// <summary>
        /// <p>评测状态</p><p>枚举值：</p><ul><li>FAILED： 失败</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>性能指标列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metrics")]
        public JudgedMetric[] Metrics{ get; set; }

        /// <summary>
        /// <p>时序数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeSeriesMetrics")]
        public PerformanceTimeSeriesPoint[] TimeSeriesMetrics{ get; set; }

        /// <summary>
        /// <p>负载阶段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Load")]
        public float? Load{ get; set; }

        /// <summary>
        /// <p>开始时间</p><p>参数格式：2026-04-23 12:23:10</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>结束时间</p><p>参数格式：2026-04-23 12:23:10</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Concurrency", this.Concurrency);
            this.SetParamSimple(map, prefix + "StageIndex", this.StageIndex);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "Metrics.", this.Metrics);
            this.SetParamArrayObj(map, prefix + "TimeSeriesMetrics.", this.TimeSeriesMetrics);
            this.SetParamSimple(map, prefix + "Load", this.Load);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
        }
    }
}

