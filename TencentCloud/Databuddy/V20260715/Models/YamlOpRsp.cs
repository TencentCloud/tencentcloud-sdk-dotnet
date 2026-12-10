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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class YamlOpRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>成功</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Success")]
        public bool? Success{ get; set; }

        /// <summary>
        /// <p>消息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// <p>汇总</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Summary")]
        public YamlSummary Summary{ get; set; }

        /// <summary>
        /// <p>模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public YamlDetail Model{ get; set; }

        /// <summary>
        /// <p>维度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dimensions")]
        public YamlDetail[] Dimensions{ get; set; }

        /// <summary>
        /// <p>指标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metrics")]
        public YamlDetail[] Metrics{ get; set; }

        /// <summary>
        /// <p>模型操作结果列表（YAML 用 models 数组写法时回填；YAML 用 model 单数写法时该字段为空，请读 Model）。model 与 models 在同一 YAML 内互斥；多 models 允许同时携带 metrics（通过 model_ref 归属）/ dimensions（与 model 解耦）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Models")]
        public YamlDetail[] Models{ get; set; }

        /// <summary>
        /// <p>实体操作结果列表（YAML 用 entities 数组写法时回填；YAML 用 entity 单数写法时该字段为空）。entity 与 entities 在同一 YAML 内互斥，不会同时出现</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Entities")]
        public YamlDetail[] Entities{ get; set; }

        /// <summary>
        /// <p>异步任务ID(Async=true时返回,同步为0)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>任务状态 PENDING/RUNNING/SUCCESS/FAILED</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public string TaskStatus{ get; set; }

        /// <summary>
        /// <p>错误摘要(仅FAILED时非空)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessage")]
        public string ErrorMessage{ get; set; }

        /// <summary>
        /// <p>Force级联下线时因无权限等原因被跳过下线的对象明细（design §3.6）。整体仍Success，这些对象未下线并在此逐项列出（含可读Reason）。同步/预算内异步等价响应均回填此字段。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkippedOfflineItems")]
        public SemanticSkippedOfflineItem[] SkippedOfflineItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Success", this.Success);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamObj(map, prefix + "Summary.", this.Summary);
            this.SetParamObj(map, prefix + "Model.", this.Model);
            this.SetParamArrayObj(map, prefix + "Dimensions.", this.Dimensions);
            this.SetParamArrayObj(map, prefix + "Metrics.", this.Metrics);
            this.SetParamArrayObj(map, prefix + "Models.", this.Models);
            this.SetParamArrayObj(map, prefix + "Entities.", this.Entities);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskStatus", this.TaskStatus);
            this.SetParamSimple(map, prefix + "ErrorMessage", this.ErrorMessage);
            this.SetParamArrayObj(map, prefix + "SkippedOfflineItems.", this.SkippedOfflineItems);
        }
    }
}

