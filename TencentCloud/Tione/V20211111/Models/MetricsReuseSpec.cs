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

    public class MetricsReuseSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 评测ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 评测名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// 被复用的模型名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// 被复用的数据集名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetName")]
        public string DatasetName{ get; set; }

        /// <summary>
        /// 用户复用的指标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attachments")]
        public EvaluationEventAttachment[] Attachments{ get; set; }

        /// <summary>
        /// 性能评测复用：复用该任务下该模型的哪个压测配置（PerformanceEvaluationConfig.Name）的全部结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerformanceEvaluationConfigName")]
        public string PerformanceEvaluationConfigName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "DatasetName", this.DatasetName);
            this.SetParamArrayObj(map, prefix + "Attachments.", this.Attachments);
            this.SetParamSimple(map, prefix + "PerformanceEvaluationConfigName", this.PerformanceEvaluationConfigName);
        }
    }
}

