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

namespace TencentCloud.Ecm.V20190719.Models
{
    using System.Collections.Generic;

    public class NetworkInterfaceAttachment : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 云主机实例ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 网卡在云主机实例内的序号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceIndex")]
        public ulong? DeviceIndex{ get; set; }

        /// <summary>
        /// 云主机所有者账户信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceAccountId")]
        public string InstanceAccountId{ get; set; }

        /// <summary>
        /// 绑定时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttachTime")]
        public string AttachTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "DeviceIndex", this.DeviceIndex);
            this.SetParamSimple(map, prefix + "InstanceAccountId", this.InstanceAccountId);
            this.SetParamSimple(map, prefix + "AttachTime", this.AttachTime);
        }
    }
}

