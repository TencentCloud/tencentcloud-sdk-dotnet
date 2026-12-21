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

    public class ModifyAgentSessionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 会话 ID（必填）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// Agent 业务 ID（必填），用于归属校验，必须与会话原绑定的 Agent 一致
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentId")]
        public string AgentId{ get; set; }

        /// <summary>
        /// 新的会话名称（可选）。去除首尾空白后需同时满足不超过 60 个字符且不超过 128 字节（约 42 个汉字），不允许纯空白；只在 SessionConfig 不传时必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionName")]
        public string SessionName{ get; set; }

        /// <summary>
        /// 会话级临时配置（可选），六类：Skills / Experts / Mcp / SystemPrompt / Model / Envs。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionConfig")]
        public SessionConfig SessionConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "AgentId", this.AgentId);
            this.SetParamSimple(map, prefix + "SessionName", this.SessionName);
            this.SetParamObj(map, prefix + "SessionConfig.", this.SessionConfig);
        }
    }
}

