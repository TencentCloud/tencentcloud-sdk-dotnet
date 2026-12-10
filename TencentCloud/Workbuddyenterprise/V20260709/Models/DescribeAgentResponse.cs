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

    public class DescribeAgentResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Agent 业务 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentId")]
        public string AgentId{ get; set; }

        /// <summary>
        /// Agent 名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentName")]
        public string AgentName{ get; set; }

        /// <summary>
        /// Agent 描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 头像 URL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvatarUrl")]
        public string AvatarUrl{ get; set; }

        /// <summary>
        /// 是否调试 Agent
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDebug")]
        public bool? IsDebug{ get; set; }

        /// <summary>
        /// 创建时间（RFC3339）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// 更新时间（RFC3339）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedTime")]
        public string ModifiedTime{ get; set; }

        /// <summary>
        /// 当前活跃 session 数（ACTIVE/CREATING/MIGRATING，未软删）；仅 DescribeAgent 读路径填充，写路径回显不下发
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveSessionCount")]
        public long? ActiveSessionCount{ get; set; }

        /// <summary>
        /// 流量路由配置（VersionId 恒为字符串，防 JS 精度丢失）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoutingSet")]
        public RoutingItem[] RoutingSet{ get; set; }

        /// <summary>
        /// A2A 对外互通配置与注册态（只读回显；原四个平铺字段收进结构）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("A2AConfig")]
        public A2AConfig A2AConfig{ get; set; }

        /// <summary>
        /// 绑定的 OneID 企业账号 ID。允许为空：未绑定的存量与新建 Agent 该字段缺省，绑定后回显绑定值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountId")]
        public string AccountId{ get; set; }

        /// <summary>
        /// 创建人 UIN（建号时落库的 SubAccountUin；主账号自建时为主账号 Uin）。未记录时缺省
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatorUin")]
        public string CreatorUin{ get; set; }

        /// <summary>
        /// 记忆开关。读路径恒下发（含 false）；字段缺失 = 状态未知，不得当作关闭。仅 DescribeAgent 读路径填充，CreateAgent / ModifyAgent 回显不下发
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemoryEnabled")]
        public bool? MemoryEnabled{ get; set; }

        /// <summary>
        /// Agent 进化开关，口径同 MemoryEnabled。当前只存标志，不产生外部副作用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemoryEvolutionEnabled")]
        public bool? MemoryEvolutionEnabled{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AgentId", this.AgentId);
            this.SetParamSimple(map, prefix + "AgentName", this.AgentName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "AvatarUrl", this.AvatarUrl);
            this.SetParamSimple(map, prefix + "IsDebug", this.IsDebug);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "ModifiedTime", this.ModifiedTime);
            this.SetParamSimple(map, prefix + "ActiveSessionCount", this.ActiveSessionCount);
            this.SetParamArrayObj(map, prefix + "RoutingSet.", this.RoutingSet);
            this.SetParamObj(map, prefix + "A2AConfig.", this.A2AConfig);
            this.SetParamSimple(map, prefix + "AccountId", this.AccountId);
            this.SetParamSimple(map, prefix + "CreatorUin", this.CreatorUin);
            this.SetParamSimple(map, prefix + "MemoryEnabled", this.MemoryEnabled);
            this.SetParamSimple(map, prefix + "MemoryEvolutionEnabled", this.MemoryEvolutionEnabled);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

