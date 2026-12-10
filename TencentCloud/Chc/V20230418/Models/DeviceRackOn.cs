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

namespace TencentCloud.Chc.V20230418.Models
{
    using System.Collections.Generic;

    public class DeviceRackOn : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 设备sn
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceSn")]
        public string DeviceSn{ get; set; }

        /// <summary>
        /// 目标机架
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstRackName")]
        public string DstRackName{ get; set; }

        /// <summary>
        /// 目标机位,服务器必传,网络设备不用传
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstPositionCode")]
        public string DstPositionCode{ get; set; }

        /// <summary>
        /// 设备ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstIp")]
        public string DstIp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeviceSn", this.DeviceSn);
            this.SetParamSimple(map, prefix + "DstRackName", this.DstRackName);
            this.SetParamSimple(map, prefix + "DstPositionCode", this.DstPositionCode);
            this.SetParamSimple(map, prefix + "DstIp", this.DstIp);
        }
    }
}

