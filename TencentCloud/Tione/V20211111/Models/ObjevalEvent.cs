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

    public class ObjevalEvent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>// Subject 事件主题：<br>// <code>MODEL_DEPLOYMENT</code>: 模型部署 -&gt; 列表页<br>// <code>MODEL</code>: 评测当前模型 -&gt; 结果页<br>// <code>MODEL_DATASET</code>: 评测当前数据集 -&gt; 列表页 + 结果页</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Subject")]
        public string Subject{ get; set; }

        /// <summary>
        /// <p>状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>关于哪个模型（从 1 开始）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelIndex")]
        public long? ModelIndex{ get; set; }

        /// <summary>
        /// <p>关于哪个评测集（从 1 开始）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetIndex")]
        public long? DatasetIndex{ get; set; }

        /// <summary>
        /// <p>进度的总量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>进度的已完成量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishedCount")]
        public long? FinishedCount{ get; set; }

        /// <summary>
        /// <p>事件开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>事件结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>已持续时长（秒）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationInSeconds")]
        public long? DurationInSeconds{ get; set; }

        /// <summary>
        /// <p>预估剩余时长（秒）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainingDurationInSeconds")]
        public long? RemainingDurationInSeconds{ get; set; }

        /// <summary>
        /// <p>评测时间附属信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attachments")]
        public EvaluationEventAttachment[] Attachments{ get; set; }

        /// <summary>
        /// <p>评测集</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dataset")]
        public SimpleCFSConfig Dataset{ get; set; }

        /// <summary>
        /// <p>客观评测用户自定义评测集裁判员模型打分进度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JudgedCount")]
        public long? JudgedCount{ get; set; }

        /// <summary>
        /// <p>推理失败数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferenceFailureCount")]
        public long? InferenceFailureCount{ get; set; }

        /// <summary>
        /// <p>打分失败数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JudgingFailureCount")]
        public long? JudgingFailureCount{ get; set; }

        /// <summary>
        /// <p>评测运行的模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobMode")]
        public string JobMode{ get; set; }

        /// <summary>
        /// <p>评测相关的模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public EvalModel Model{ get; set; }

        /// <summary>
        /// <p>失败原因错误码；Status 为 PENDING 时可能承载排队原因对应的错误码；空字符串表示无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureCode")]
        public string FailureCode{ get; set; }

        /// <summary>
        /// <p>失败原因；Status 为 PENDING 时可能承载排队原因；空字符串表示无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureReason")]
        public string FailureReason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Subject", this.Subject);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ModelIndex", this.ModelIndex);
            this.SetParamSimple(map, prefix + "DatasetIndex", this.DatasetIndex);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "FinishedCount", this.FinishedCount);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "DurationInSeconds", this.DurationInSeconds);
            this.SetParamSimple(map, prefix + "RemainingDurationInSeconds", this.RemainingDurationInSeconds);
            this.SetParamArrayObj(map, prefix + "Attachments.", this.Attachments);
            this.SetParamObj(map, prefix + "Dataset.", this.Dataset);
            this.SetParamSimple(map, prefix + "JudgedCount", this.JudgedCount);
            this.SetParamSimple(map, prefix + "InferenceFailureCount", this.InferenceFailureCount);
            this.SetParamSimple(map, prefix + "JudgingFailureCount", this.JudgingFailureCount);
            this.SetParamSimple(map, prefix + "JobMode", this.JobMode);
            this.SetParamObj(map, prefix + "Model.", this.Model);
            this.SetParamSimple(map, prefix + "FailureCode", this.FailureCode);
            this.SetParamSimple(map, prefix + "FailureReason", this.FailureReason);
        }
    }
}

