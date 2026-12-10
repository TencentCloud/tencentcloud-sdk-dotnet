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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class AgentSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Agent基本配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Profile")]
        public AgentProfile Profile{ get; set; }

        /// <summary>
        /// <p>系统提示词</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Instructions")]
        public string Instructions{ get; set; }

        /// <summary>
        /// <p>主模型配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public AgentModelConfig Model{ get; set; }

        /// <summary>
        /// <p>工具信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolList")]
        public AgentToolConfig[] ToolList{ get; set; }

        /// <summary>
        /// <p>插件信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PluginList")]
        public AgentPluginConfig[] PluginList{ get; set; }

        /// <summary>
        /// <p>技能信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillList")]
        public AgentSkillConfig[] SkillList{ get; set; }

        /// <summary>
        /// <p>高级设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedConfig")]
        public AgentAdvancedConfig AdvancedConfig{ get; set; }

        /// <summary>
        /// <p>调用方执行的 Function Tool 列表</p><p>入参限制：仅在 C 端用户态 Agent 场景可用，B 端配置态 Agent  忽略该字段与</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalToolList")]
        public AgentExternalToolConfig[] ExternalToolList{ get; set; }

        /// <summary>
        /// <p>子 Agent执行来源</p><p>枚举值：</p><ul><li>0： 应用内子 Agent</li><li>1： 引用已发布的应用</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderType")]
        public long? ProviderType{ get; set; }

        /// <summary>
        /// <p>引用应用的Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferenceAppId")]
        public string ReferenceAppId{ get; set; }

        /// <summary>
        /// <p>内置工具信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuiltinToolList")]
        public AgentBuiltinToolConfig[] BuiltinToolList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Profile.", this.Profile);
            this.SetParamSimple(map, prefix + "Instructions", this.Instructions);
            this.SetParamObj(map, prefix + "Model.", this.Model);
            this.SetParamArrayObj(map, prefix + "ToolList.", this.ToolList);
            this.SetParamArrayObj(map, prefix + "PluginList.", this.PluginList);
            this.SetParamArrayObj(map, prefix + "SkillList.", this.SkillList);
            this.SetParamObj(map, prefix + "AdvancedConfig.", this.AdvancedConfig);
            this.SetParamArrayObj(map, prefix + "ExternalToolList.", this.ExternalToolList);
            this.SetParamSimple(map, prefix + "ProviderType", this.ProviderType);
            this.SetParamSimple(map, prefix + "ReferenceAppId", this.ReferenceAppId);
            this.SetParamArrayObj(map, prefix + "BuiltinToolList.", this.BuiltinToolList);
        }
    }
}

