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

    public class CapacityProbingConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 测试方式，取值为 `BY_DURATION`（按时间）或 `BY_REQUEST_COUNT`（按请求数量）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TestMethod")]
        public string TestMethod{ get; set; }

        /// <summary>
        /// 起始并发数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartConcurrency")]
        public long? StartConcurrency{ get; set; }

        /// <summary>
        /// 递增步长
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConcurrencyIncrement")]
        public long? ConcurrencyIncrement{ get; set; }

        /// <summary>
        /// 梯度时长（秒），每个梯度持续的时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepDurationInSeconds")]
        public long? StepDurationInSeconds{ get; set; }

        /// <summary>
        /// 输入长度（Token 数）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTokenNumber")]
        public long? InputTokenNumber{ get; set; }

        /// <summary>
        /// 输出长度（Token 数）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputTokenNumber")]
        public long? OutputTokenNumber{ get; set; }

        /// <summary>
        /// 预热配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmupConfig")]
        public WarmupConfig WarmupConfig{ get; set; }

        /// <summary>
        /// 终止条件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoppingCondition")]
        public EvaluationStoppingCondition StoppingCondition{ get; set; }

        /// <summary>
        /// 发送策略，`WAITING` 表示等待 worker 收到响应，`CONTINUOUS` 表示不等待持续发送
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SendingStrategy")]
        public string SendingStrategy{ get; set; }

        /// <summary>
        /// 目标 TPM，单位为万 TPM，例如 20 表示 200000 TPM
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetTPM")]
        public float? TargetTPM{ get; set; }

        /// <summary>
        /// TPM 探测比例，例如 [0.5, 0.75, 1, 1.2] 表示探测达到 50%、75%、100%、120% 目标 TPM 时的性能表现
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TPMProbeRatios")]
        public float?[] TPMProbeRatios{ get; set; }

        /// <summary>
        /// 达到目标 TPM 后的持续压测时长（秒）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetTPMInSeconds")]
        public long? TargetTPMInSeconds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TestMethod", this.TestMethod);
            this.SetParamSimple(map, prefix + "StartConcurrency", this.StartConcurrency);
            this.SetParamSimple(map, prefix + "ConcurrencyIncrement", this.ConcurrencyIncrement);
            this.SetParamSimple(map, prefix + "StepDurationInSeconds", this.StepDurationInSeconds);
            this.SetParamSimple(map, prefix + "InputTokenNumber", this.InputTokenNumber);
            this.SetParamSimple(map, prefix + "OutputTokenNumber", this.OutputTokenNumber);
            this.SetParamObj(map, prefix + "WarmupConfig.", this.WarmupConfig);
            this.SetParamObj(map, prefix + "StoppingCondition.", this.StoppingCondition);
            this.SetParamSimple(map, prefix + "SendingStrategy", this.SendingStrategy);
            this.SetParamSimple(map, prefix + "TargetTPM", this.TargetTPM);
            this.SetParamArraySimple(map, prefix + "TPMProbeRatios.", this.TPMProbeRatios);
            this.SetParamSimple(map, prefix + "TargetTPMInSeconds", this.TargetTPMInSeconds);
        }
    }
}

