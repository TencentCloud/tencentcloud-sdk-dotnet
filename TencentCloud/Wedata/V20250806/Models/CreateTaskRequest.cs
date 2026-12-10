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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class CreateTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>项目ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>任务基本属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskBaseAttribute")]
        public CreateTaskBaseAttribute TaskBaseAttribute{ get; set; }

        /// <summary>
        /// <p>任务配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskConfiguration")]
        public CreateTaskConfiguration TaskConfiguration{ get; set; }

        /// <summary>
        /// <p>任务调度配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskSchedulerConfiguration")]
        public CreateTaskSchedulerConfiguration TaskSchedulerConfiguration{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamObj(map, prefix + "TaskBaseAttribute.", this.TaskBaseAttribute);
            this.SetParamObj(map, prefix + "TaskConfiguration.", this.TaskConfiguration);
            this.SetParamObj(map, prefix + "TaskSchedulerConfiguration.", this.TaskSchedulerConfiguration);
        }
    }
}

