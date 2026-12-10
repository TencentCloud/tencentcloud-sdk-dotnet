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

namespace TencentCloud.Iotvideoindustry.V20201201.Models
{
    using System.Collections.Generic;

    public class AllDeviceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 设备唯一标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceId")]
        public string DeviceId{ get; set; }

        /// <summary>
        /// 设备类型；2：IPC
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public long? DeviceType{ get; set; }

        /// <summary>
        /// 设备状态；0：设备不在线；1：设备在线；2：设备隔离中；3：设备未注册
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// 设备扩展属性
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraInformation")]
        public string ExtraInformation{ get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// 设备绑定分组路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupPath")]
        public string GroupPath{ get; set; }

        /// <summary>
        /// 设备编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceCode")]
        public string DeviceCode{ get; set; }

        /// <summary>
        /// 是否存在录像,，0:不存在；1：存在
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRecord")]
        public long? IsRecord{ get; set; }

        /// <summary>
        /// 该设备是否可录制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Recordable")]
        public long? Recordable{ get; set; }

        /// <summary>
        /// 设备接入协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// 组Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// 组名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeviceId", this.DeviceId);
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ExtraInformation", this.ExtraInformation);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "GroupPath", this.GroupPath);
            this.SetParamSimple(map, prefix + "DeviceCode", this.DeviceCode);
            this.SetParamSimple(map, prefix + "IsRecord", this.IsRecord);
            this.SetParamSimple(map, prefix + "Recordable", this.Recordable);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
        }
    }
}

