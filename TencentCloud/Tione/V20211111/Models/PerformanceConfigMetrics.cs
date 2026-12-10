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

    public class PerformanceConfigMetrics : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>压测配置名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigName")]
        public string ConfigName{ get; set; }

        /// <summary>
        /// <p>该配置下的评测状态</p><p>枚举值：</p><ul><li>COMPLETED： 配置任务完成</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>失败时的错误码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureCode")]
        public string FailureCode{ get; set; }

        /// <summary>
        /// <p>失败后的详细错误信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureReason")]
        public string FailureReason{ get; set; }

        /// <summary>
        /// <p>该配置的评测模式</p><p>枚举值：</p><ul><li>CONCURRENCY_TEST： 多并发压测</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>各阶段（并发数/梯度）的指标结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StageMetrics")]
        public PerformanceStageMetrics[] StageMetrics{ get; set; }

        /// <summary>
        /// <p>配置压测执行时长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationInSeconds")]
        public ulong? DurationInSeconds{ get; set; }

        /// <summary>
        /// 仅 LOG_REPLAY 模式有值：本次回放结果与 CLS 原始日志记录值的聚合对比
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplayComparison")]
        public ReplayComparison ReplayComparison{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConfigName", this.ConfigName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "FailureCode", this.FailureCode);
            this.SetParamSimple(map, prefix + "FailureReason", this.FailureReason);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamArrayObj(map, prefix + "StageMetrics.", this.StageMetrics);
            this.SetParamSimple(map, prefix + "DurationInSeconds", this.DurationInSeconds);
            this.SetParamObj(map, prefix + "ReplayComparison.", this.ReplayComparison);
        }
    }
}

