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

    public class DeviceStatusInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 设备ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WID")]
        public string WID{ get; set; }

        /// <summary>
        /// 设备状态（online=normal+fault、offline）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceStatus")]
        public string DeviceStatus{ get; set; }

        /// <summary>
        /// 设备状态更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceStatusUpdateTime")]
        public string DeviceStatusUpdateTime{ get; set; }

        /// <summary>
        /// 设备业务状态（normal、fault、offline）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 推流状态。推流中-true，未推流-false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAlive")]
        public bool? IsAlive{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WID", this.WID);
            this.SetParamSimple(map, prefix + "DeviceStatus", this.DeviceStatus);
            this.SetParamSimple(map, prefix + "DeviceStatusUpdateTime", this.DeviceStatusUpdateTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "IsAlive", this.IsAlive);
        }
    }
}

