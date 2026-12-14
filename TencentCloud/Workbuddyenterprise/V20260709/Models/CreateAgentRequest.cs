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

    public class CreateAgentRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Agent 名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentName")]
        public string AgentName{ get; set; }

        /// <summary>
        /// <p>Agent 描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>头像 URL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvatarUrl")]
        public string AvatarUrl{ get; set; }

        /// <summary>
        /// <p>模型标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>Manifest v2.0 原文（JSON 字符串），作为 default 版本初始内容。ConnectorSet 非空时 Manifest 不可为空，否则返回 InvalidParameter</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Manifest")]
        public string Manifest{ get; set; }

        /// <summary>
        /// <p>该 Agent 最终绑定的连接器集合（全量覆盖语义）：缺省 = 不绑定连接器；非空 = 物化为 manifest v2 mcp_servers 网关条目。ConnectorSet 非空时 Manifest 不可为空，否则返回 InvalidParameter</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectorSet")]
        public ConnectorRefInput[] ConnectorSet{ get; set; }

        /// <summary>
        /// <p>绑定的 OneID 企业账号 ID。非空时必须是当前主账号已在企业授权表（t_managed_agent_enterprise_authorization）中授权的租户，否则返回 UnauthorizedOperation.AccountNotAuthorized。绑定后不可修改。TrimSpace 后长度 1~64 字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountId")]
        public string AccountId{ get; set; }

        /// <summary>
        /// <p>记忆开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemoryEnabled")]
        public bool? MemoryEnabled{ get; set; }

        /// <summary>
        /// <p>能力介绍（Agent 级属性，不跟版本）。结构为有序块数组 {Blocks:[...]}；缺省 / null / Blocks 为空数组 = 未配置，读侧回退 Description。最多 8 块、图片块 ≤6、视频块 ≤1、序列化后 ≤32 KB；图片/视频地址必须是 DescribeUploadCredential（Kind=PUBLIC）返回的 PublicUrl 前缀下的 http(s) 地址，否则返回 InvalidParameter.CapabilityIntro</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CapabilityIntro")]
        public CapabilityIntro CapabilityIntro{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AgentName", this.AgentName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "AvatarUrl", this.AvatarUrl);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamSimple(map, prefix + "Manifest", this.Manifest);
            this.SetParamArrayObj(map, prefix + "ConnectorSet.", this.ConnectorSet);
            this.SetParamSimple(map, prefix + "AccountId", this.AccountId);
            this.SetParamSimple(map, prefix + "MemoryEnabled", this.MemoryEnabled);
            this.SetParamObj(map, prefix + "CapabilityIntro.", this.CapabilityIntro);
        }
    }
}

