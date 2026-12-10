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

namespace TencentCloud.Weilingwith.V20230427.Models
{
    using System.Collections.Generic;

    public class DeviceStatusStatRes : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 工作空间Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public long? WorkspaceId{ get; set; }

        /// <summary>
        /// 汇总数。在线（正常+故障） + 离线
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// 正常数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NormalSum")]
        public long? NormalSum{ get; set; }

        /// <summary>
        /// 离线数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineSum")]
        public long? OfflineSum{ get; set; }

        /// <summary>
        /// 故障数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaultSum")]
        public long? FaultSum{ get; set; }

        /// <summary>
        /// 设备类型概览列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceTypeOverviewSet")]
        public DeviceTypeOverview[] DeviceTypeOverviewSet{ get; set; }

        /// <summary>
        /// 设备类型统计列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatLevelSet")]
        public StatLevel[] StatLevelSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "NormalSum", this.NormalSum);
            this.SetParamSimple(map, prefix + "OfflineSum", this.OfflineSum);
            this.SetParamSimple(map, prefix + "FaultSum", this.FaultSum);
            this.SetParamArrayObj(map, prefix + "DeviceTypeOverviewSet.", this.DeviceTypeOverviewSet);
            this.SetParamArrayObj(map, prefix + "StatLevelSet.", this.StatLevelSet);
        }
    }
}

