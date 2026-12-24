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

    public class CreateTriggerWorkflowRunRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>项目ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>工作流ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowId")]
        public string WorkflowId{ get; set; }

        /// <summary>
        /// <p>自定义运行参数，如果为空或者null则使用工作流最新配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedParams")]
        public SchedulingParameter[] AdvancedParams{ get; set; }

        /// <summary>
        /// <p>本次需要运行指定的任务ID集合，如果为null或为空则运行全部</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskIds")]
        public string[] TaskIds{ get; set; }

        /// <summary>
        /// <p>指定的调度资源组id，为空默认原资源组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchedulingResourceGroupId")]
        public string SchedulingResourceGroupId{ get; set; }

        /// <summary>
        /// <p>指定的集成资源组id，为空默认原资源组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntegrationResourceGroupId")]
        public string IntegrationResourceGroupId{ get; set; }

        /// <summary>
        /// <p>运行类型</p><p>枚举值：</p><ul><li>1： 普通运行</li><li>2： 高级运行</li><li>3： 重新启动持续运行的工作流</li></ul><p>普通运行和高级运行无需传入，系统根据 AdvancedParams 是否传入自动推断。重新启动(3)必须显式传入</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecuteType")]
        public ulong? ExecuteType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "WorkflowId", this.WorkflowId);
            this.SetParamArrayObj(map, prefix + "AdvancedParams.", this.AdvancedParams);
            this.SetParamArraySimple(map, prefix + "TaskIds.", this.TaskIds);
            this.SetParamSimple(map, prefix + "SchedulingResourceGroupId", this.SchedulingResourceGroupId);
            this.SetParamSimple(map, prefix + "IntegrationResourceGroupId", this.IntegrationResourceGroupId);
            this.SetParamSimple(map, prefix + "ExecuteType", this.ExecuteType);
        }
    }
}

