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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class AnalysisAgentHealth : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 健康状态。取值：NEEDS_ACTION / IMPROVABLE / GOOD / UNCHECKED
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthStatus")]
        public string HealthStatus{ get; set; }

        /// <summary>
        /// 检查后智能体配置或绑定资产有变化，结果已过期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stale")]
        public bool? Stale{ get; set; }

        /// <summary>
        /// BLOCKER 级别结论数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockerCount")]
        public long? BlockerCount{ get; set; }

        /// <summary>
        /// SUGGESTION 级别结论数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuggestionCount")]
        public long? SuggestionCount{ get; set; }

        /// <summary>
        /// HINT 级别结论数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HintCount")]
        public long? HintCount{ get; set; }

        /// <summary>
        /// 最近一次成功检查的完成时间，毫秒时间戳；从未成功检查过为 0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastCheckTime")]
        public string LastCheckTime{ get; set; }

        /// <summary>
        /// 进行中的检查 ID；空串表示没有进行中的检查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningCheckId")]
        public string RunningCheckId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HealthStatus", this.HealthStatus);
            this.SetParamSimple(map, prefix + "Stale", this.Stale);
            this.SetParamSimple(map, prefix + "BlockerCount", this.BlockerCount);
            this.SetParamSimple(map, prefix + "SuggestionCount", this.SuggestionCount);
            this.SetParamSimple(map, prefix + "HintCount", this.HintCount);
            this.SetParamSimple(map, prefix + "LastCheckTime", this.LastCheckTime);
            this.SetParamSimple(map, prefix + "RunningCheckId", this.RunningCheckId);
        }
    }
}

