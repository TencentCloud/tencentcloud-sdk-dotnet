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

    public class EvaluationComparisonModelSummary : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 模型身份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public ComparisonModelIdentity Model{ get; set; }

        /// <summary>
        /// 该模型身份出现过的评测类别，去重
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Categories")]
        public string[] Categories{ get; set; }

        /// <summary>
        /// 按 MainTaskId 去重后的逻辑任务数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskCount")]
        public long? TaskCount{ get; set; }

        /// <summary>
        /// latest execution 状态为 COMPLETED 的逻辑任务数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompletedTaskCount")]
        public long? CompletedTaskCount{ get; set; }

        /// <summary>
        /// 该模型身份下已完成执行记录的最近结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestEvaluationTime")]
        public string LatestEvaluationTime{ get; set; }

        /// <summary>
        /// 该模型身份关联过的评测模板，按评测类别加模板ID去重，名称取最近一次快照
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Templates")]
        public ComparisonTemplateBrief[] Templates{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Model.", this.Model);
            this.SetParamArraySimple(map, prefix + "Categories.", this.Categories);
            this.SetParamSimple(map, prefix + "TaskCount", this.TaskCount);
            this.SetParamSimple(map, prefix + "CompletedTaskCount", this.CompletedTaskCount);
            this.SetParamSimple(map, prefix + "LatestEvaluationTime", this.LatestEvaluationTime);
            this.SetParamArrayObj(map, prefix + "Templates.", this.Templates);
        }
    }
}

