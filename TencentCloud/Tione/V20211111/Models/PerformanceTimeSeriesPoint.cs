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

    public class PerformanceTimeSeriesPoint : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据点时间戳，RFC3339 格式，如 `2026-04-01T10:00:30+08:00`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public string Timestamp{ get; set; }

        /// <summary>
        /// 距离评测开始的秒数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElapsedSeconds")]
        public ulong? ElapsedSeconds{ get; set; }

        /// <summary>
        /// 该时刻的各项指标值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metrics")]
        public JudgedMetric[] Metrics{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "ElapsedSeconds", this.ElapsedSeconds);
            this.SetParamArrayObj(map, prefix + "Metrics.", this.Metrics);
        }
    }
}

