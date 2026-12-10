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

    public class DescribeCWPSummaryResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>暴露机器数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExposedMachineCount")]
        public long? ExposedMachineCount{ get; set; }

        /// <summary>
        /// <p>未安装主机安全Agent的机器数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UninstalledAgentCount")]
        public long? UninstalledAgentCount{ get; set; }

        /// <summary>
        /// <p>Agent已离线的机器数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineAgentCount")]
        public long? OfflineAgentCount{ get; set; }

        /// <summary>
        /// <p>基础版的机器数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnauthorizedAgentCount")]
        public long? UnauthorizedAgentCount{ get; set; }

        /// <summary>
        /// <p>新机器数量（最近15天）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewMachineCount")]
        public long? NewMachineCount{ get; set; }

        /// <summary>
        /// <p>未防护机器数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotProtectedCount")]
        public long? NotProtectedCount{ get; set; }

        /// <summary>
        /// <p>多云主机统计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudMachineInfo")]
        public CloudMachineInfo[] CloudMachineInfo{ get; set; }

        /// <summary>
        /// <p>剩余配额</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeftQuota")]
        public ulong? LeftQuota{ get; set; }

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
            this.SetParamSimple(map, prefix + "ExposedMachineCount", this.ExposedMachineCount);
            this.SetParamSimple(map, prefix + "UninstalledAgentCount", this.UninstalledAgentCount);
            this.SetParamSimple(map, prefix + "OfflineAgentCount", this.OfflineAgentCount);
            this.SetParamSimple(map, prefix + "UnauthorizedAgentCount", this.UnauthorizedAgentCount);
            this.SetParamSimple(map, prefix + "NewMachineCount", this.NewMachineCount);
            this.SetParamSimple(map, prefix + "NotProtectedCount", this.NotProtectedCount);
            this.SetParamArrayObj(map, prefix + "CloudMachineInfo.", this.CloudMachineInfo);
            this.SetParamSimple(map, prefix + "LeftQuota", this.LeftQuota);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

