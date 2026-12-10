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

namespace TencentCloud.Tdai.V20250717.Models
{
    using System.Collections.Generic;

    public class ModifyAgentInstanceParametersRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 任务类型, 可选，默认default
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// 更新的参数列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Parameters")]
        public Parameter Parameters{ get; set; }

        /// <summary>
        /// 风险SQL智能体参数列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlAgentParameter")]
        public SqlAgentParameter SqlAgentParameter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamObj(map, prefix + "Parameters.", this.Parameters);
            this.SetParamObj(map, prefix + "SqlAgentParameter.", this.SqlAgentParameter);
        }
    }
}

