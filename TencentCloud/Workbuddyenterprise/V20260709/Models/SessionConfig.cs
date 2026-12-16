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

namespace TencentCloud.Workbuddyenterprise.V20260709.Models
{
    using System.Collections.Generic;

    public class SessionConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 会话级 Skill 声明集合；不传=不动
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Skills")]
        public SessionConfigSkillSet Skills{ get; set; }

        /// <summary>
        /// 会话级专家声明集合；不传=不动
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Experts")]
        public SessionConfigExpertSet Experts{ get; set; }

        /// <summary>
        /// 会话级 MCP 声明集合（connectorId 简写或自定义 mcpJson）；不传=不动
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mcp")]
        public SessionConfigMCPSet Mcp{ get; set; }

        /// <summary>
        /// 会话级系统提示词调整；不传=不动
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemPrompt")]
        public SessionConfigSystemPrompt SystemPrompt{ get; set; }

        /// <summary>
        /// 会话级临时模型覆盖（单值，只有覆盖语义）；空串=不动
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// 会话级环境变量集合；不传=不动
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Envs")]
        public SessionConfigEnvSet Envs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Skills.", this.Skills);
            this.SetParamObj(map, prefix + "Experts.", this.Experts);
            this.SetParamObj(map, prefix + "Mcp.", this.Mcp);
            this.SetParamObj(map, prefix + "SystemPrompt.", this.SystemPrompt);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamObj(map, prefix + "Envs.", this.Envs);
        }
    }
}

