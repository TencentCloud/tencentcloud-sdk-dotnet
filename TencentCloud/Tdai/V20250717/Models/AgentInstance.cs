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

    public class AgentInstance : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>智能体实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>智能体实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>智能体ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentId")]
        public string AgentId{ get; set; }

        /// <summary>
        /// <p>智能体名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentName")]
        public string AgentName{ get; set; }

        /// <summary>
        /// <p>智能体类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentInternalName")]
        public string AgentInternalName{ get; set; }

        /// <summary>
        /// <p>智能体服务模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentType")]
        public string AgentType{ get; set; }

        /// <summary>
        /// <p>智能体版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentVersion")]
        public string AgentVersion{ get; set; }

        /// <summary>
        /// <p>智能体实例状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>智能体实例参数列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Parameters")]
        public Parameter[] Parameters{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>修改时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>资源绑定Tag列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagItem[] Tags{ get; set; }

        /// <summary>
        /// <p>部署位置,intranet-共享版，userVpc-专享版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployPlace")]
        public string DeployPlace{ get; set; }

        /// <summary>
        /// <p>关联的告警策略ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyIds")]
        public string[] PolicyIds{ get; set; }

        /// <summary>
        /// <p>无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClawConfig")]
        public ClawConfigInfo ClawConfig{ get; set; }

        /// <summary>
        /// <p>无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowedActions")]
        public string[] AllowedActions{ get; set; }

        /// <summary>
        /// <p>无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastActiveTime")]
        public string LastActiveTime{ get; set; }

        /// <summary>
        /// <p>无</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>发货进度详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatingProgress")]
        public CreatingProgress CreatingProgress{ get; set; }

        /// <summary>
        /// <p>实例关联的角色名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleName")]
        public string RoleName{ get; set; }

        /// <summary>
        /// <p>实例下线时间</p><p>参数格式：2026-08-12 17:02:43</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineTime")]
        public string OfflineTime{ get; set; }

        /// <summary>
        /// <p>商业化资源归属</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// <p>具备能力</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Capabilities")]
        public string[] Capabilities{ get; set; }

        /// <summary>
        /// <p>是否是免部署实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeploymentFree")]
        public bool? DeploymentFree{ get; set; }

        /// <summary>
        /// <p>agent memory 服务详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentMem")]
        public AgentMemInfo AgentMem{ get; set; }

        /// <summary>
        /// <p>关联的 memory（AGM）实例ID（仅免部署实例有值）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemInstanceId")]
        public string MemInstanceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "AgentId", this.AgentId);
            this.SetParamSimple(map, prefix + "AgentName", this.AgentName);
            this.SetParamSimple(map, prefix + "AgentInternalName", this.AgentInternalName);
            this.SetParamSimple(map, prefix + "AgentType", this.AgentType);
            this.SetParamSimple(map, prefix + "AgentVersion", this.AgentVersion);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "Parameters.", this.Parameters);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "DeployPlace", this.DeployPlace);
            this.SetParamArraySimple(map, prefix + "PolicyIds.", this.PolicyIds);
            this.SetParamObj(map, prefix + "ClawConfig.", this.ClawConfig);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamArraySimple(map, prefix + "AllowedActions.", this.AllowedActions);
            this.SetParamSimple(map, prefix + "LastActiveTime", this.LastActiveTime);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "CreatingProgress.", this.CreatingProgress);
            this.SetParamSimple(map, prefix + "RoleName", this.RoleName);
            this.SetParamSimple(map, prefix + "OfflineTime", this.OfflineTime);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamArraySimple(map, prefix + "Capabilities.", this.Capabilities);
            this.SetParamSimple(map, prefix + "DeploymentFree", this.DeploymentFree);
            this.SetParamObj(map, prefix + "AgentMem.", this.AgentMem);
            this.SetParamSimple(map, prefix + "MemInstanceId", this.MemInstanceId);
        }
    }
}

