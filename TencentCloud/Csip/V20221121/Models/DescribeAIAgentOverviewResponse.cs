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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeAIAgentOverviewResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>AI Agent 资产统计列表（按主机资产 AgentName 分组）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AIAgentStat")]
        public AIAgentStat[] AIAgentStat{ get; set; }

        /// <summary>
        /// <p>沙箱模块统计列表（ACL/DLP/LLM_AUDIT），含规则开启数、主机生效覆盖、未处理告警与今日新增告警</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SandboxStat")]
        public SandboxStat[] SandboxStat{ get; set; }

        /// <summary>
        /// <p>技能扫描统计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillScanStat")]
        public SkillScanStat SkillScanStat{ get; set; }

        /// <summary>
        /// <p>资产凭据统计（按凭据指纹去重的凭据组数）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CredStat")]
        public CredStat CredStat{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "AIAgentStat.", this.AIAgentStat);
            this.SetParamArrayObj(map, prefix + "SandboxStat.", this.SandboxStat);
            this.SetParamObj(map, prefix + "SkillScanStat.", this.SkillScanStat);
            this.SetParamObj(map, prefix + "CredStat.", this.CredStat);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

