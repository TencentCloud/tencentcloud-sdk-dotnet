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

    public class PerformanceEvaluationConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>性能评测配置名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>性能评测模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>多并发模式配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConcurrencyTestConfig")]
        public ConcurrencyTestConfig ConcurrencyTestConfig{ get; set; }

        /// <summary>
        /// <p>容量探测配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CapacityProbeConfig")]
        public CapacityProbingConfig CapacityProbeConfig{ get; set; }

        /// <summary>
        /// <p>指标名列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObservedMetrics")]
        public string[] ObservedMetrics{ get; set; }

        /// <summary>
        /// <p>评测集</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSet")]
        public EvaluationSet EvaluationSet{ get; set; }

        /// <summary>
        /// <p>评测集来源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetSource")]
        public string DatasetSource{ get; set; }

        /// <summary>
        /// <p>Tokenizer路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenizerPath")]
        public string TokenizerPath{ get; set; }

        /// <summary>
        /// <p>推理超参</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferenceParams")]
        public string InferenceParams{ get; set; }

        /// <summary>
        /// CLS 日志数据回放模式配置 【后端校验】Mode = LOG_REPLAY 时必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogReplayConfig")]
        public LogReplayConfig LogReplayConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamObj(map, prefix + "ConcurrencyTestConfig.", this.ConcurrencyTestConfig);
            this.SetParamObj(map, prefix + "CapacityProbeConfig.", this.CapacityProbeConfig);
            this.SetParamArraySimple(map, prefix + "ObservedMetrics.", this.ObservedMetrics);
            this.SetParamObj(map, prefix + "EvaluationSet.", this.EvaluationSet);
            this.SetParamSimple(map, prefix + "DatasetSource", this.DatasetSource);
            this.SetParamSimple(map, prefix + "TokenizerPath", this.TokenizerPath);
            this.SetParamSimple(map, prefix + "InferenceParams", this.InferenceParams);
            this.SetParamObj(map, prefix + "LogReplayConfig.", this.LogReplayConfig);
        }
    }
}

