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

    public class ComparisonTaskOption : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 执行记录ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 该执行记录所属的逻辑任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainTaskId")]
        public string MainTaskId{ get; set; }

        /// <summary>
        /// 是该 TaskId 中的模型下标，从 0 开始 同一模型在不同 execution 中的下标可以不同，前端必须原样回传，不能跨 execution 复用 与其它接口响应中从 1 开始的 ModelIndex 不是同一口径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelIndex")]
        public long? ModelIndex{ get; set; }

        /// <summary>
        /// 该执行记录中这个下标对应的模型身份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public ComparisonModelIdentity Model{ get; set; }

        /// <summary>
        /// 评测类别，QUALITY 为效果评测、EFFICIENCY 为性能评测
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// 该执行记录使用的评测模板ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationTemplateId")]
        public string EvaluationTemplateId{ get; set; }

        /// <summary>
        /// 评测模板名称快照，查不到时为空，由前端退回展示模板ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationTemplateName")]
        public string EvaluationTemplateName{ get; set; }

        /// <summary>
        /// 任务名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// 执行记录结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// 逻辑任务内的执行序号，从 1 开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutionSeq")]
        public long? ExecutionSeq{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "MainTaskId", this.MainTaskId);
            this.SetParamSimple(map, prefix + "ModelIndex", this.ModelIndex);
            this.SetParamObj(map, prefix + "Model.", this.Model);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "EvaluationTemplateId", this.EvaluationTemplateId);
            this.SetParamSimple(map, prefix + "EvaluationTemplateName", this.EvaluationTemplateName);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "ExecutionSeq", this.ExecutionSeq);
        }
    }
}

