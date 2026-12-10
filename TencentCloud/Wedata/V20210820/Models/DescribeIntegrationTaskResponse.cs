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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class DescribeIntegrationTaskResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskInfo")]
        public IntegrationTaskInfo TaskInfo{ get; set; }

        /// <summary>
        /// <p>采集器统计信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentStatus")]
        public AgentStatus AgentStatus{ get; set; }

        /// <summary>
        /// <p>任务版本信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskVersion")]
        public TaskVersionInstance TaskVersion{ get; set; }

        /// <summary>
        /// <p>历史实例信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskVersionList")]
        public RealtimeTaskInstanceVO[] TaskVersionList{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "TaskInfo.", this.TaskInfo);
            this.SetParamObj(map, prefix + "AgentStatus.", this.AgentStatus);
            this.SetParamObj(map, prefix + "TaskVersion.", this.TaskVersion);
            this.SetParamArrayObj(map, prefix + "TaskVersionList.", this.TaskVersionList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

