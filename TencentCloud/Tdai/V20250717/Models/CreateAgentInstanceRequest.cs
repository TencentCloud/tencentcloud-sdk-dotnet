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

    public class CreateAgentInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>智能体ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentId")]
        public string AgentId{ get; set; }

        /// <summary>
        /// <p>智能体版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentVersion")]
        public string AgentVersion{ get; set; }

        /// <summary>
        /// <p>实例名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>智能体实例的参数列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Parameters")]
        public Parameter[] Parameters{ get; set; }

        /// <summary>
        /// <p>资源的标签信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagItem[] Tags{ get; set; }

        /// <summary>
        /// <p>无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public long? TemplateId{ get; set; }

        /// <summary>
        /// <p>无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Skills")]
        public string[] Skills{ get; set; }

        /// <summary>
        /// <p>无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SoulId")]
        public long? SoulId{ get; set; }

        /// <summary>
        /// <p>无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>企业版是否使用平台大账号模式发货</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsePlatformAccount")]
        public bool? UsePlatformAccount{ get; set; }

        /// <summary>
        /// <p>是否是免部署实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeploymentFree")]
        public bool? DeploymentFree{ get; set; }

        /// <summary>
        /// <p>是否支持记忆</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableMemory")]
        public bool? EnableMemory{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AgentId", this.AgentId);
            this.SetParamSimple(map, prefix + "AgentVersion", this.AgentVersion);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamArrayObj(map, prefix + "Parameters.", this.Parameters);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamArraySimple(map, prefix + "Skills.", this.Skills);
            this.SetParamSimple(map, prefix + "SoulId", this.SoulId);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "UsePlatformAccount", this.UsePlatformAccount);
            this.SetParamSimple(map, prefix + "DeploymentFree", this.DeploymentFree);
            this.SetParamSimple(map, prefix + "EnableMemory", this.EnableMemory);
        }
    }
}

