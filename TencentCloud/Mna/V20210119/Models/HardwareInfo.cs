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

namespace TencentCloud.Mna.V20210119.Models
{
    using System.Collections.Generic;

    public class HardwareInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>设备ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceId")]
        public string DeviceId{ get; set; }

        /// <summary>
        /// <p>设备名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// <p>激活时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveTime")]
        public string ActiveTime{ get; set; }

        /// <summary>
        /// <p>最后在线时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastOnlineTime")]
        public string LastOnlineTime{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>厂商备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VendorDescription")]
        public string VendorDescription{ get; set; }

        /// <summary>
        /// <p>license计费模式： 1，租户月付费 2，厂商月付费 3，license永久授权<br>注：后续将废弃此参数，新接入请使用LicensePayMode和Payer</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseChargingMode")]
        public long? LicenseChargingMode{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>硬件序列号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SN")]
        public string SN{ get; set; }

        /// <summary>
        /// <p>license授权有效期<br>0：月度授权<br>1：永久授权</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicensePayMode")]
        public long? LicensePayMode{ get; set; }

        /// <summary>
        /// <p>付费方<br>0：客户付费<br>1：厂商付费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Payer")]
        public long? Payer{ get; set; }

        /// <summary>
        /// <p>设备分组ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// <p>设备分组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>设备无流量包处理方式，0: 按量付费，1: 截断加速</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowTrunc")]
        public long? FlowTrunc{ get; set; }

        /// <summary>
        /// <p>厂商设备ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HardwareId")]
        public string HardwareId{ get; set; }

        /// <summary>
        /// <p>接入环境</p><p>枚举值：</p><ul><li>0： 公有云网关</li><li>1： 自有网关</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessScope")]
        public ulong? AccessScope{ get; set; }

        /// <summary>
        /// <p>生效的可接入自有网关集群 ID 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowedClusterIds")]
        public string[] AllowedClusterIds{ get; set; }

        /// <summary>
        /// <p>可接入集群配置来源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessClustersSource")]
        public string AccessClustersSource{ get; set; }

        /// <summary>
        /// <p>可接入网关地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowedRegions")]
        public string[] AllowedRegions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeviceId", this.DeviceId);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "ActiveTime", this.ActiveTime);
            this.SetParamSimple(map, prefix + "LastOnlineTime", this.LastOnlineTime);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "VendorDescription", this.VendorDescription);
            this.SetParamSimple(map, prefix + "LicenseChargingMode", this.LicenseChargingMode);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "SN", this.SN);
            this.SetParamSimple(map, prefix + "LicensePayMode", this.LicensePayMode);
            this.SetParamSimple(map, prefix + "Payer", this.Payer);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "FlowTrunc", this.FlowTrunc);
            this.SetParamSimple(map, prefix + "HardwareId", this.HardwareId);
            this.SetParamSimple(map, prefix + "AccessScope", this.AccessScope);
            this.SetParamArraySimple(map, prefix + "AllowedClusterIds.", this.AllowedClusterIds);
            this.SetParamSimple(map, prefix + "AccessClustersSource", this.AccessClustersSource);
            this.SetParamArraySimple(map, prefix + "AllowedRegions.", this.AllowedRegions);
        }
    }
}

