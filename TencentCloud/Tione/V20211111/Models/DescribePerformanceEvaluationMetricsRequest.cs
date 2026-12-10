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

    public class DescribePerformanceEvaluationMetricsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// <p>任务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 为 true 时跳过时序数据，响应不返回 TimeSeriesMetrics
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipTimeSeriesMetrics")]
        public bool? SkipTimeSeriesMetrics{ get; set; }

        /// <summary>
        /// 为 true 时结合各配置的 ObservedMetrics 过滤，只返回被观察的指标； 某配置 ObservedMetrics 为空时该配置不过滤（返回全量）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterObservedMetrics")]
        public bool? FilterObservedMetrics{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "SkipTimeSeriesMetrics", this.SkipTimeSeriesMetrics);
            this.SetParamSimple(map, prefix + "FilterObservedMetrics", this.FilterObservedMetrics);
        }
    }
}

