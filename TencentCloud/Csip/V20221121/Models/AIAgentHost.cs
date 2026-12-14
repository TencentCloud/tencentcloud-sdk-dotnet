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

    public class AIAgentHost : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>主机 UUID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UUID")]
        public string UUID{ get; set; }

        /// <summary>
        /// <p>实例 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// <p>实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>该主机上的 AI Agent 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentList")]
        public AIAgentAgentInfo[] AgentList{ get; set; }

        /// <summary>
        /// <p>主机元数据风险列表，主机上任一 Agent 命中即计入</p><p>枚举值：</p><ul><li>AK_TMP：元数据可获取临时密钥</li><li>USER_DATA：元数据可获取用户数据</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataRiskList")]
        public string[] MetadataRiskList{ get; set; }

        /// <summary>
        /// <p>首次识别时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityTimeFirst")]
        public string IdentityTimeFirst{ get; set; }

        /// <summary>
        /// <p>最近识别时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityTimeLast")]
        public string IdentityTimeLast{ get; set; }

        /// <summary>
        /// <p>资产识别方式</p><p>枚举值：</p><ul><li>ASSET：资产识别</li><li>NETWORK：网络识别</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityMethod")]
        public string IdentityMethod{ get; set; }

        /// <summary>
        /// <p>该主机的沙箱信息：流量/命令沙箱插件状态与各模块统计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SandboxStat")]
        public AIAgentHostSandbox SandboxStat{ get; set; }

        /// <summary>
        /// <p>该主机的技能扫描统计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillStat")]
        public SkillHostStat SkillStat{ get; set; }

        /// <summary>
        /// <p>主机付费版本</p><p>枚举值：</p><ul><li>空（付费版本不可知：云主机信息缺失）</li><li>BASIC：基础版</li><li>PRO：专业版</li><li>ULTIMATE：旗舰版</li><li>CHEAP_PRO：普惠版</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayStatus")]
        public string PayStatus{ get; set; }

        /// <summary>
        /// <p>主机基础信息，包括机器类型、IP、标签、主机唯一标识和地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineInfo")]
        public AIAgentMachineInfo MachineInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UUID", this.UUID);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamArrayObj(map, prefix + "AgentList.", this.AgentList);
            this.SetParamArraySimple(map, prefix + "MetadataRiskList.", this.MetadataRiskList);
            this.SetParamSimple(map, prefix + "IdentityTimeFirst", this.IdentityTimeFirst);
            this.SetParamSimple(map, prefix + "IdentityTimeLast", this.IdentityTimeLast);
            this.SetParamSimple(map, prefix + "IdentityMethod", this.IdentityMethod);
            this.SetParamObj(map, prefix + "SandboxStat.", this.SandboxStat);
            this.SetParamObj(map, prefix + "SkillStat.", this.SkillStat);
            this.SetParamSimple(map, prefix + "PayStatus", this.PayStatus);
            this.SetParamObj(map, prefix + "MachineInfo.", this.MachineInfo);
        }
    }
}

