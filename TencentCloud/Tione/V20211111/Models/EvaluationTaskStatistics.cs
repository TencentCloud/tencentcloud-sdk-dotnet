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

    public class EvaluationTaskStatistics : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 权限范围内的逻辑任务总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTaskCount")]
        public long? TotalTaskCount{ get; set; }

        /// <summary>
        /// latest execution 状态为 COMPLETED 的逻辑任务数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompletedTaskCount")]
        public long? CompletedTaskCount{ get; set; }

        /// <summary>
        /// latest execution 状态为 EVALUATING 的逻辑任务数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvaluatingTaskCount")]
        public long? EvaluatingTaskCount{ get; set; }

        /// <summary>
        /// latest execution 由评测模板创建的逻辑任务数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateTaskCount")]
        public long? TemplateTaskCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalTaskCount", this.TotalTaskCount);
            this.SetParamSimple(map, prefix + "CompletedTaskCount", this.CompletedTaskCount);
            this.SetParamSimple(map, prefix + "EvaluatingTaskCount", this.EvaluatingTaskCount);
            this.SetParamSimple(map, prefix + "TemplateTaskCount", this.TemplateTaskCount);
        }
    }
}

