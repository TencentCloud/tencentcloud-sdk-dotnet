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

    public class LogReplayConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 预热比例，范围 [0, 1]，例如 0.1 表示用前 10% 的回放数据进行预热
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmupRatio")]
        public float? WarmupRatio{ get; set; }

        /// <summary>
        /// 回放模式 "BY_TIMESTAMP":  按时间戳回放，按日志原始时间间隔还原真实流量节奏 "BY_CONCURRENCY": 多并发回放，以固定并发回放日志请求 "BY_SESSION_ID": 按 session id 回放，按会话粒度组织并回放请求
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplayMode")]
        public string ReplayMode{ get; set; }

        /// <summary>
        /// 数据集中 session id 对应的字段名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionIdField")]
        public string SessionIdField{ get; set; }

        /// <summary>
        /// 数据集中时间戳对应的字段名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimestampField")]
        public string TimestampField{ get; set; }

        /// <summary>
        /// 数据集中请求体对应的字段名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestBodyField")]
        public string RequestBodyField{ get; set; }

        /// <summary>
        /// 并发上限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrency")]
        public long? MaxConcurrency{ get; set; }

        /// <summary>
        /// 终止条件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoppingCondition")]
        public EvaluationStoppingCondition StoppingCondition{ get; set; }

        /// <summary>
        /// 动态控制并发的配置，JSON 格式的字符串 根据运行时指标动态调整并发，目前仅支持 ttft、tpm 两类指标，填写示例：{"ttft": 2.0, "tpm": 100000}
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DynamicConcurrencyControl")]
        public string DynamicConcurrencyControl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WarmupRatio", this.WarmupRatio);
            this.SetParamSimple(map, prefix + "ReplayMode", this.ReplayMode);
            this.SetParamSimple(map, prefix + "SessionIdField", this.SessionIdField);
            this.SetParamSimple(map, prefix + "TimestampField", this.TimestampField);
            this.SetParamSimple(map, prefix + "RequestBodyField", this.RequestBodyField);
            this.SetParamSimple(map, prefix + "MaxConcurrency", this.MaxConcurrency);
            this.SetParamObj(map, prefix + "StoppingCondition.", this.StoppingCondition);
            this.SetParamSimple(map, prefix + "DynamicConcurrencyControl", this.DynamicConcurrencyControl);
        }
    }
}

