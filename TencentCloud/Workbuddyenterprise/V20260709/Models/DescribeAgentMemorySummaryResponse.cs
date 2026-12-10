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

    public class DescribeAgentMemorySummaryResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 回显
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentId")]
        public string AgentId{ get; set; }

        /// <summary>
        /// 回显
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionId")]
        public string VersionId{ get; set; }

        /// <summary>
        /// Agent 当前的记忆开关。关闭时已有概览照常返回
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemoryEnabled")]
        public bool? MemoryEnabled{ get; set; }

        /// <summary>
        /// 该版本的共享记忆（Agent 级）。仅创建人与管理员可见
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentMemory")]
        public MemoryScopeSummary AgentMemory{ get; set; }

        /// <summary>
        /// 调用者本人的个人记忆，Visible 恒为 true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserMemory")]
        public MemoryScopeSummary UserMemory{ get; set; }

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
            this.SetParamSimple(map, prefix + "VersionId", this.VersionId);
            this.SetParamSimple(map, prefix + "MemoryEnabled", this.MemoryEnabled);
            this.SetParamObj(map, prefix + "AgentMemory.", this.AgentMemory);
            this.SetParamObj(map, prefix + "UserMemory.", this.UserMemory);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

