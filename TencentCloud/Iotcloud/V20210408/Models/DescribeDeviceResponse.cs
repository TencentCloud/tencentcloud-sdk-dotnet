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

namespace TencentCloud.Iotcloud.V20210408.Models
{
    using System.Collections.Generic;

    public class DescribeDeviceResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 设备名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// 设备是否在线，0不在线，1在线，3未激活
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Online")]
        public ulong? Online{ get; set; }

        /// <summary>
        /// 设备登录时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginTime")]
        public ulong? LoginTime{ get; set; }

        /// <summary>
        /// 设备固件版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// 设备最后更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastUpdateTime")]
        public ulong? LastUpdateTime{ get; set; }

        /// <summary>
        /// 设备证书
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceCert")]
        public string DeviceCert{ get; set; }

        /// <summary>
        /// 设备密钥
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DevicePsk")]
        public string DevicePsk{ get; set; }

        /// <summary>
        /// 设备属性
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public DeviceTag[] Tags{ get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public ulong? DeviceType{ get; set; }

        /// <summary>
        /// 国际移动设备识别码 IMEI
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Imei")]
        public string Imei{ get; set; }

        /// <summary>
        /// 运营商类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Isp")]
        public ulong? Isp{ get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnIP")]
        public ulong? ConnIP{ get; set; }

        /// <summary>
        /// NB IoT运营商处的DeviceID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NbiotDeviceID")]
        [System.Obsolete]
        public string NbiotDeviceID{ get; set; }

        /// <summary>
        /// Lora设备的dev eui
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoraDevEui")]
        public string LoraDevEui{ get; set; }

        /// <summary>
        /// Lora设备的mote type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoraMoteType")]
        public ulong? LoraMoteType{ get; set; }

        /// <summary>
        /// 设备的sdk日志等级
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogLevel")]
        public ulong? LogLevel{ get; set; }

        /// <summary>
        /// 首次上线时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstOnlineTime")]
        public ulong? FirstOnlineTime{ get; set; }

        /// <summary>
        /// 最近下线时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastOfflineTime")]
        public ulong? LastOfflineTime{ get; set; }

        /// <summary>
        /// 设备创建时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// 设备证书获取状态，0 未获取过设备密钥, 1 已获取过设备密钥
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertState")]
        public ulong? CertState{ get; set; }

        /// <summary>
        /// 设备启用状态
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableState")]
        public ulong? EnableState{ get; set; }

        /// <summary>
        /// 设备标签
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public DeviceLabel[] Labels{ get; set; }

        /// <summary>
        /// MQTT客户端IP地址
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientIP")]
        public string ClientIP{ get; set; }

        /// <summary>
        /// 设备固件更新时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirmwareUpdateTime")]
        public ulong? FirmwareUpdateTime{ get; set; }

        /// <summary>
        /// 创建者账号ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUserId")]
        public ulong? CreateUserId{ get; set; }

        /// <summary>
        /// NB IoT运营商处的DeviceID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NBIoTDeviceID")]
        public string NBIoTDeviceID{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "Online", this.Online);
            this.SetParamSimple(map, prefix + "LoginTime", this.LoginTime);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "LastUpdateTime", this.LastUpdateTime);
            this.SetParamSimple(map, prefix + "DeviceCert", this.DeviceCert);
            this.SetParamSimple(map, prefix + "DevicePsk", this.DevicePsk);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "Imei", this.Imei);
            this.SetParamSimple(map, prefix + "Isp", this.Isp);
            this.SetParamSimple(map, prefix + "ConnIP", this.ConnIP);
            this.SetParamSimple(map, prefix + "NbiotDeviceID", this.NbiotDeviceID);
            this.SetParamSimple(map, prefix + "LoraDevEui", this.LoraDevEui);
            this.SetParamSimple(map, prefix + "LoraMoteType", this.LoraMoteType);
            this.SetParamSimple(map, prefix + "LogLevel", this.LogLevel);
            this.SetParamSimple(map, prefix + "FirstOnlineTime", this.FirstOnlineTime);
            this.SetParamSimple(map, prefix + "LastOfflineTime", this.LastOfflineTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "CertState", this.CertState);
            this.SetParamSimple(map, prefix + "EnableState", this.EnableState);
            this.SetParamArrayObj(map, prefix + "Labels.", this.Labels);
            this.SetParamSimple(map, prefix + "ClientIP", this.ClientIP);
            this.SetParamSimple(map, prefix + "FirmwareUpdateTime", this.FirmwareUpdateTime);
            this.SetParamSimple(map, prefix + "CreateUserId", this.CreateUserId);
            this.SetParamSimple(map, prefix + "NBIoTDeviceID", this.NBIoTDeviceID);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

