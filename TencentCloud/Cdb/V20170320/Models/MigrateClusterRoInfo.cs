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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class MigrateClusterRoInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 只读实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoInstanceId")]
        public string RoInstanceId{ get; set; }

        /// <summary>
        /// 只读实例CPU核数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// 只读实例内存大小，单位：MB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// 只读实例硬盘大小，单位：GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Volume")]
        public long? Volume{ get; set; }

        /// <summary>
        /// 磁盘类型。 CLOUD_SSD: SSD云硬盘; CLOUD_HSSD: 增强型SSD云硬盘
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskType")]
        public string DiskType{ get; set; }

        /// <summary>
        /// 可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 迁移实例类型。支持值包括： "CLOUD_NATIVE_CLUSTER" - 云盘版标准型实例， "CLOUD_NATIVE_CLUSTER_EXCLUSIVE" - 云盘版加强型实例。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public string DeviceType{ get; set; }

        /// <summary>
        /// 只读实例所在ro组，例：cdbrg-xxx
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoGroupId")]
        public string RoGroupId{ get; set; }

        /// <summary>
        /// 实例当前告警策略id数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcAlarmPolicyList")]
        public long?[] SrcAlarmPolicyList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RoInstanceId", this.RoInstanceId);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "Volume", this.Volume);
            this.SetParamSimple(map, prefix + "DiskType", this.DiskType);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "RoGroupId", this.RoGroupId);
            this.SetParamArraySimple(map, prefix + "SrcAlarmPolicyList.", this.SrcAlarmPolicyList);
        }
    }
}

