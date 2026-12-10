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

namespace TencentCloud.Dcdb.V20180411.Models
{
    using System.Collections.Generic;

    public class RegionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 地域英文ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 地域数字ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public long? RegionId{ get; set; }

        /// <summary>
        /// 地域中文名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// 可用区列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneList")]
        public ZonesInfo[] ZoneList{ get; set; }

        /// <summary>
        /// 可选择的主可用区和从可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableChoice")]
        public ShardZoneChooseInfo[] AvailableChoice{ get; set; }

        /// <summary>
        /// 主机类型，如：物理机：Machine，容器：Container。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostType")]
        public string HostType{ get; set; }

        /// <summary>
        /// Cpu类型，如：英特尔：Intel/AMD，海光：Hygon
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuType")]
        public string CpuType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamArrayObj(map, prefix + "ZoneList.", this.ZoneList);
            this.SetParamArrayObj(map, prefix + "AvailableChoice.", this.AvailableChoice);
            this.SetParamSimple(map, prefix + "HostType", this.HostType);
            this.SetParamSimple(map, prefix + "CpuType", this.CpuType);
        }
    }
}

