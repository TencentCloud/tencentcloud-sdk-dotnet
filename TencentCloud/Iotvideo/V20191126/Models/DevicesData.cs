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

namespace TencentCloud.Iotvideo.V20191126.Models
{
    using System.Collections.Generic;

    public class DevicesData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 设备TID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tid")]
        public string Tid{ get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// 激活时间 0代表未激活
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveTime")]
        public ulong? ActiveTime{ get; set; }

        /// <summary>
        /// 设备是否被禁用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Disabled")]
        public bool? Disabled{ get; set; }

        /// <summary>
        /// 设备推流状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StreamStatus")]
        public bool? StreamStatus{ get; set; }

        /// <summary>
        /// 固件版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtaVersion")]
        public string OtaVersion{ get; set; }

        /// <summary>
        /// 设备在线状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Online")]
        public ulong? Online{ get; set; }

        /// <summary>
        /// 设备最后上线时间（mqtt连接成功时间），UNIX时间戳，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastOnlineTime")]
        public ulong? LastOnlineTime{ get; set; }

        /// <summary>
        /// 物模型json数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IotModel")]
        public string IotModel{ get; set; }

        /// <summary>
        /// 设备固件最新更新时间，UNIX时间戳，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastUpdateTime")]
        public ulong? LastUpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Tid", this.Tid);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "ActiveTime", this.ActiveTime);
            this.SetParamSimple(map, prefix + "Disabled", this.Disabled);
            this.SetParamSimple(map, prefix + "StreamStatus", this.StreamStatus);
            this.SetParamSimple(map, prefix + "OtaVersion", this.OtaVersion);
            this.SetParamSimple(map, prefix + "Online", this.Online);
            this.SetParamSimple(map, prefix + "LastOnlineTime", this.LastOnlineTime);
            this.SetParamSimple(map, prefix + "IotModel", this.IotModel);
            this.SetParamSimple(map, prefix + "LastUpdateTime", this.LastUpdateTime);
        }
    }
}

