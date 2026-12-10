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

namespace TencentCloud.Tms.V20200713.Models
{
    using System.Collections.Generic;

    public class Device : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 用户IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IP")]
        public string IP{ get; set; }

        /// <summary>
        /// Mac地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mac")]
        public string Mac{ get; set; }

        /// <summary>
        /// 设备指纹Token
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenId")]
        public string TokenId{ get; set; }

        /// <summary>
        /// 设备指纹ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceId")]
        public string DeviceId{ get; set; }

        /// <summary>
        /// 设备序列号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IMEI")]
        public string IMEI{ get; set; }

        /// <summary>
        /// IOS设备，Identifier For Advertising（广告标识符）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IDFA")]
        public string IDFA{ get; set; }

        /// <summary>
        /// IOS设备，IDFV - Identifier For Vendor（应用开发商标识符）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IDFV")]
        public string IDFV{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IP", this.IP);
            this.SetParamSimple(map, prefix + "Mac", this.Mac);
            this.SetParamSimple(map, prefix + "TokenId", this.TokenId);
            this.SetParamSimple(map, prefix + "DeviceId", this.DeviceId);
            this.SetParamSimple(map, prefix + "IMEI", this.IMEI);
            this.SetParamSimple(map, prefix + "IDFA", this.IDFA);
            this.SetParamSimple(map, prefix + "IDFV", this.IDFV);
        }
    }
}

