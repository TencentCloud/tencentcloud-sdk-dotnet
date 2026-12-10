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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class AvailableRegion : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 区域名称，如“ap-beijing”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 区域名称，如“bj”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// 区域可用情况，当区域内至少有一个可用区处于可售状态时，取值为AVAILABLE，否则为UNAVAILABLE
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionStatus")]
        public string RegionStatus{ get; set; }

        /// <summary>
        /// 可用区数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zones")]
        public AvailableZone[] Zones{ get; set; }

        /// <summary>
        /// 区域中文名称，如“广州”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionCnName")]
        public string RegionCnName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamSimple(map, prefix + "RegionStatus", this.RegionStatus);
            this.SetParamArrayObj(map, prefix + "Zones.", this.Zones);
            this.SetParamSimple(map, prefix + "RegionCnName", this.RegionCnName);
        }
    }
}

