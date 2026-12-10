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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class UpdateFirmwareRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 产品ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductID")]
        public string ProductID{ get; set; }

        /// <summary>
        /// 设备名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// 固件新的版本号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirmwareVersion")]
        public string FirmwareVersion{ get; set; }

        /// <summary>
        /// 固件原版本号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirmwareOriVersion")]
        public string FirmwareOriVersion{ get; set; }

        /// <summary>
        /// 固件升级方式；0 静默升级 1 用户确认升级   不填默认静默升级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeMethod")]
        public ulong? UpgradeMethod{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductID", this.ProductID);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "FirmwareVersion", this.FirmwareVersion);
            this.SetParamSimple(map, prefix + "FirmwareOriVersion", this.FirmwareOriVersion);
            this.SetParamSimple(map, prefix + "UpgradeMethod", this.UpgradeMethod);
        }
    }
}

