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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class DescribeGeneralStatResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 云主机总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachinesAll")]
        public ulong? MachinesAll{ get; set; }

        /// <summary>
        /// 云主机没有安装主机安全客户端的总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachinesUninstalled")]
        public ulong? MachinesUninstalled{ get; set; }

        /// <summary>
        /// 主机安全客户端总数的总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentsAll")]
        public ulong? AgentsAll{ get; set; }

        /// <summary>
        /// 主机安全客户端在线的总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentsOnline")]
        public ulong? AgentsOnline{ get; set; }

        /// <summary>
        /// 主机安全客户端 离线+关机 的总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentsOffline")]
        public ulong? AgentsOffline{ get; set; }

        /// <summary>
        /// 主机安全客户端专业版的总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentsPro")]
        public ulong? AgentsPro{ get; set; }

        /// <summary>
        /// 主机安全客户端基础版的总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentsBasic")]
        public ulong? AgentsBasic{ get; set; }

        /// <summary>
        /// 7天内到期的预付费专业版总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentsProExpireWithInSevenDays")]
        public ulong? AgentsProExpireWithInSevenDays{ get; set; }

        /// <summary>
        /// 风险主机总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskMachine")]
        public ulong? RiskMachine{ get; set; }

        /// <summary>
        /// 已关机总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Shutdown")]
        public ulong? Shutdown{ get; set; }

        /// <summary>
        /// 已离线总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offline")]
        public ulong? Offline{ get; set; }

        /// <summary>
        /// 旗舰版主机数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlagshipMachineCnt")]
        public ulong? FlagshipMachineCnt{ get; set; }

        /// <summary>
        /// 保护天数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectDays")]
        public ulong? ProtectDays{ get; set; }

        /// <summary>
        /// 15天内新增的主机数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddedOnTheFifteen")]
        public ulong? AddedOnTheFifteen{ get; set; }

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
            this.SetParamSimple(map, prefix + "MachinesAll", this.MachinesAll);
            this.SetParamSimple(map, prefix + "MachinesUninstalled", this.MachinesUninstalled);
            this.SetParamSimple(map, prefix + "AgentsAll", this.AgentsAll);
            this.SetParamSimple(map, prefix + "AgentsOnline", this.AgentsOnline);
            this.SetParamSimple(map, prefix + "AgentsOffline", this.AgentsOffline);
            this.SetParamSimple(map, prefix + "AgentsPro", this.AgentsPro);
            this.SetParamSimple(map, prefix + "AgentsBasic", this.AgentsBasic);
            this.SetParamSimple(map, prefix + "AgentsProExpireWithInSevenDays", this.AgentsProExpireWithInSevenDays);
            this.SetParamSimple(map, prefix + "RiskMachine", this.RiskMachine);
            this.SetParamSimple(map, prefix + "Shutdown", this.Shutdown);
            this.SetParamSimple(map, prefix + "Offline", this.Offline);
            this.SetParamSimple(map, prefix + "FlagshipMachineCnt", this.FlagshipMachineCnt);
            this.SetParamSimple(map, prefix + "ProtectDays", this.ProtectDays);
            this.SetParamSimple(map, prefix + "AddedOnTheFifteen", this.AddedOnTheFifteen);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

