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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class SyncAccessConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>账号 AppId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>账号 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>账号昵称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// <p>账号所属集团成员 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string MemberId{ get; set; }

        /// <summary>
        /// <p>是否已配置日志接入。任一产品已配置即为已配置</p>枚举值：0：未配置1：已配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsConfig")]
        public long? IsConfig{ get; set; }

        /// <summary>
        /// <p>是否存在创建中的主题。存储天数变更不算创建中</p>枚举值：0：不存在1：存在
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExistCreating")]
        public long? ExistCreating{ get; set; }

        /// <summary>
        /// <p>按产品给出的接入配置状态。产品范围是本次结果中出现过的产品</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductAccessStatus")]
        public ProductAccessStatus[] ProductAccessStatus{ get; set; }

        /// <summary>
        /// <p>地域是否与当前账号一致。当前固定返回 true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSameRegion")]
        public bool? IsSameRegion{ get; set; }

        /// <summary>
        /// <p>当前写入的日志格式版本。无版本记录为 V1</p>枚举值：V1：老版V2：新版
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// <p>升级阶段。为空表示未在升级，升级中版本仍是当前写入版本</p>枚举值：空：未在升级PREPARING：创建新版资源HANDOVER：切换中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MigrationPhase")]
        public string MigrationPhase{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "MemberId", this.MemberId);
            this.SetParamSimple(map, prefix + "IsConfig", this.IsConfig);
            this.SetParamSimple(map, prefix + "ExistCreating", this.ExistCreating);
            this.SetParamArrayObj(map, prefix + "ProductAccessStatus.", this.ProductAccessStatus);
            this.SetParamSimple(map, prefix + "IsSameRegion", this.IsSameRegion);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "MigrationPhase", this.MigrationPhase);
        }
    }
}

