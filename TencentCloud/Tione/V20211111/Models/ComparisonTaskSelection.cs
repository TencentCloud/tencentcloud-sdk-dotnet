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

    public class ComparisonTaskSelection : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 执行记录ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 必须原样使用 Context 为当前 TaskId 返回的值，不能由前端计算或跨 execution 复用 从 0 开始，与其它接口响应中从 1 开始的 ModelIndex 不是同一口径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelIndex")]
        public long? ModelIndex{ get; set; }

        /// <summary>
        /// 该模型要查询的评测项与指标范围
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluationSetSelections")]
        public ComparisonEvaluationSetSelection[] EvaluationSetSelections{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "ModelIndex", this.ModelIndex);
            this.SetParamArrayObj(map, prefix + "EvaluationSetSelections.", this.EvaluationSetSelections);
        }
    }
}

