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

    public class ConcurrencyTestConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 测试方式，取值为 `BY_DURATION`（按时间）或 `BY_REQUEST_COUNT`（按请求数量），默认 `BY_DURATION`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TestMethod")]
        public string TestMethod{ get; set; }

        /// <summary>
        /// 并发数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Concurrency")]
        public long?[] Concurrency{ get; set; }

        /// <summary>
        /// 上下文上限长度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContextLength")]
        public long? ContextLength{ get; set; }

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
        /// 评测持续时间（秒），TestMethod 为 `BY_DURATION` 时生效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationInSeconds")]
        public long? DurationInSeconds{ get; set; }

        /// <summary>
        /// 请求数（与并发数对应），TestMethod 为 `BY_REQUEST_COUNT` 时生效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestNumber")]
        public long?[] RequestNumber{ get; set; }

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
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TestMethod", this.TestMethod);
            this.SetParamArraySimple(map, prefix + "Concurrency.", this.Concurrency);
            this.SetParamSimple(map, prefix + "ContextLength", this.ContextLength);
            this.SetParamSimple(map, prefix + "InputTokenNumber", this.InputTokenNumber);
            this.SetParamSimple(map, prefix + "OutputTokenNumber", this.OutputTokenNumber);
            this.SetParamSimple(map, prefix + "DurationInSeconds", this.DurationInSeconds);
            this.SetParamArraySimple(map, prefix + "RequestNumber.", this.RequestNumber);
            this.SetParamObj(map, prefix + "WarmupConfig.", this.WarmupConfig);
            this.SetParamObj(map, prefix + "StoppingCondition.", this.StoppingCondition);
            this.SetParamSimple(map, prefix + "SendingStrategy", this.SendingStrategy);
        }
    }
}

