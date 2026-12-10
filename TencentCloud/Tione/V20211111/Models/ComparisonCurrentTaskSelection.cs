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

    public class ComparisonCurrentTaskSelection : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 模型身份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public ComparisonModelIdentity Model{ get; set; }

        /// <summary>
        /// 评测类别，QUALITY 为效果评测、EFFICIENCY 为性能评测
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// 评测模板ID，与模型身份、评测类别共同定位一个对比分组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationTemplateId")]
        public string EvaluationTemplateId{ get; set; }

        /// <summary>
        /// 该分组使用的执行记录ID；必须落在该分组的候选执行记录里，否则报参数错误
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 必须使用 Context 为当前 TaskId 返回的值，从 0 开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelIndex")]
        public long? ModelIndex{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Model.", this.Model);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "EvaluationTemplateId", this.EvaluationTemplateId);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "ModelIndex", this.ModelIndex);
        }
    }
}

