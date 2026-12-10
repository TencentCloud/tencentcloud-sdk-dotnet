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

namespace TencentCloud.Tse.V20201207.Models
{
    using System.Collections.Generic;

    public class NetworkAccessControl : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 访问模式：Whitelist|Blacklist
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// 白名单列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CidrWhiteList")]
        public string[] CidrWhiteList{ get; set; }

        /// <summary>
        /// 黑名单列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CidrBlackList")]
        public string[] CidrBlackList{ get; set; }

        /// <summary>
        /// 访问策略来源：GlobalConfig / Custom。Describe 回填；Modify 入参不传默认 Custom。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessControlSource")]
        public string AccessControlSource{ get; set; }

        /// <summary>
        /// 全局配置ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GlobalConfigId")]
        public string GlobalConfigId{ get; set; }

        /// <summary>
        /// 引用配置名（Describe 回填）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigName")]
        public string ConfigName{ get; set; }

        /// <summary>
        /// 引用配置的 Type（Describe 回填）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigType")]
        public string ConfigType{ get; set; }

        /// <summary>
        /// 同步状态：pushing / synced / failed（Describe 回填）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStatus")]
        public string SyncStatus{ get; set; }

        /// <summary>
        /// 同步失败原因（Describe 回填）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMessage")]
        public string SyncMessage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamArraySimple(map, prefix + "CidrWhiteList.", this.CidrWhiteList);
            this.SetParamArraySimple(map, prefix + "CidrBlackList.", this.CidrBlackList);
            this.SetParamSimple(map, prefix + "AccessControlSource", this.AccessControlSource);
            this.SetParamSimple(map, prefix + "GlobalConfigId", this.GlobalConfigId);
            this.SetParamSimple(map, prefix + "ConfigName", this.ConfigName);
            this.SetParamSimple(map, prefix + "ConfigType", this.ConfigType);
            this.SetParamSimple(map, prefix + "SyncStatus", this.SyncStatus);
            this.SetParamSimple(map, prefix + "SyncMessage", this.SyncMessage);
        }
    }
}

