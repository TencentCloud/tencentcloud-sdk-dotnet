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

    public class ModifyProjectRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>目标修改的项目ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>项目显示名称，可以为中文名,需要租户范围内唯一</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>true/false则修改，不带该参数不修改。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskSubmitApproval")]
        public bool? TaskSubmitApproval{ get; set; }

        /// <summary>
        /// <p>资源池信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourcePoolInfo")]
        public ResourcePoolInfo ResourcePoolInfo{ get; set; }

        /// <summary>
        /// <p>项目管理员</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectManagers")]
        public string[] ProjectManagers{ get; set; }

        /// <summary>
        /// <p>调度任务严格模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStrictMode")]
        public bool? TaskStrictMode{ get; set; }

        /// <summary>
        /// <p>以后新增选项可以直接通过前端的json格式写入去实现</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraOptions")]
        public string ExtraOptions{ get; set; }

        /// <summary>
        /// <p>项目类型，SIMPLE：简单模式 STANDARD：标准模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>项目负责人</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectOwner")]
        public string[] ProjectOwner{ get; set; }

        /// <summary>
        /// <p>更新类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyType")]
        public string ModifyType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "TaskSubmitApproval", this.TaskSubmitApproval);
            this.SetParamObj(map, prefix + "ResourcePoolInfo.", this.ResourcePoolInfo);
            this.SetParamArraySimple(map, prefix + "ProjectManagers.", this.ProjectManagers);
            this.SetParamSimple(map, prefix + "TaskStrictMode", this.TaskStrictMode);
            this.SetParamSimple(map, prefix + "ExtraOptions", this.ExtraOptions);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamArraySimple(map, prefix + "ProjectOwner.", this.ProjectOwner);
            this.SetParamSimple(map, prefix + "ModifyType", this.ModifyType);
        }
    }
}

