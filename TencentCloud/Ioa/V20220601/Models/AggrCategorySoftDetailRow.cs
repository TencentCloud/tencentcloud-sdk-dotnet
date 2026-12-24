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

namespace TencentCloud.Ioa.V20220601.Models
{
    using System.Collections.Generic;

    public class AggrCategorySoftDetailRow : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>软件列表行序号（从 0 开始递增）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// <p>软件名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>盗版风险</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PiracyRisk")]
        public long? PiracyRisk{ get; set; }

        /// <summary>
        /// <p>系统平台</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsType")]
        public long? OsType{ get; set; }

        /// <summary>
        /// <p>企业名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorpName")]
        public string CorpName{ get; set; }

        /// <summary>
        /// <p>安装设备数量(只支持32位)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstalledDeviceNum")]
        public long? InstalledDeviceNum{ get; set; }

        /// <summary>
        /// <p>盗版安装设备数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PiracyInstalledDeviceNum")]
        public long? PiracyInstalledDeviceNum{ get; set; }

        /// <summary>
        /// <p>已安装用户数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstalledUserNum")]
        public long? InstalledUserNum{ get; set; }

        /// <summary>
        /// <p>盗版软件用户数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PiracyInstalledUserNum")]
        public long? PiracyInstalledUserNum{ get; set; }

        /// <summary>
        /// <p>授权总数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthNum")]
        public long? AuthNum{ get; set; }

        /// <summary>
        /// <p>正版率</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GenuineRate")]
        public float? GenuineRate{ get; set; }

        /// <summary>
        /// <p>有新版本可升级的设备数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradableDeviceNum")]
        public long? UpgradableDeviceNum{ get; set; }

        /// <summary>
        /// <p>有新版本可升级的设备数量（下线废弃）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeDeviceNum")]
        public long? UpgradeDeviceNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "PiracyRisk", this.PiracyRisk);
            this.SetParamSimple(map, prefix + "OsType", this.OsType);
            this.SetParamSimple(map, prefix + "CorpName", this.CorpName);
            this.SetParamSimple(map, prefix + "InstalledDeviceNum", this.InstalledDeviceNum);
            this.SetParamSimple(map, prefix + "PiracyInstalledDeviceNum", this.PiracyInstalledDeviceNum);
            this.SetParamSimple(map, prefix + "InstalledUserNum", this.InstalledUserNum);
            this.SetParamSimple(map, prefix + "PiracyInstalledUserNum", this.PiracyInstalledUserNum);
            this.SetParamSimple(map, prefix + "AuthNum", this.AuthNum);
            this.SetParamSimple(map, prefix + "GenuineRate", this.GenuineRate);
            this.SetParamSimple(map, prefix + "UpgradableDeviceNum", this.UpgradableDeviceNum);
            this.SetParamSimple(map, prefix + "UpgradeDeviceNum", this.UpgradeDeviceNum);
        }
    }
}

