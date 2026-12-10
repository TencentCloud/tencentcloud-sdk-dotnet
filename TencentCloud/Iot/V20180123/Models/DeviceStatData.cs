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

namespace TencentCloud.Iot.V20180123.Models
{
    using System.Collections.Generic;

    public class DeviceStatData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 时间点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Datetime")]
        public string Datetime{ get; set; }

        /// <summary>
        /// 在线设备数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceOnline")]
        public ulong? DeviceOnline{ get; set; }

        /// <summary>
        /// 激活设备数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceActive")]
        public ulong? DeviceActive{ get; set; }

        /// <summary>
        /// 设备总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceTotal")]
        public ulong? DeviceTotal{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Datetime", this.Datetime);
            this.SetParamSimple(map, prefix + "DeviceOnline", this.DeviceOnline);
            this.SetParamSimple(map, prefix + "DeviceActive", this.DeviceActive);
            this.SetParamSimple(map, prefix + "DeviceTotal", this.DeviceTotal);
        }
    }
}

