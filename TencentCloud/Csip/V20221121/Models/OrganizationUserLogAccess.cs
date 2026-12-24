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

    public class OrganizationUserLogAccess : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>账号AppId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>账号Uin信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>昵称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// <p>所属部门</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        /// <p>加入方式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JoinType")]
        public string JoinType{ get; set; }

        /// <summary>
        /// <p>开启的产品列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductList")]
        public string[] ProductList{ get; set; }

        /// <summary>
        /// <p>云账号类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public ulong? CloudType{ get; set; }

        /// <summary>
        /// <p>成员Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string MemberId{ get; set; }

        /// <summary>
        /// <p>是否共享: 1共享，2非共享</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShared")]
        public long? IsShared{ get; set; }

        /// <summary>
        /// <p>是否自购: 1自购 2非自购</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSelfBuy")]
        public long? IsSelfBuy{ get; set; }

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
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamSimple(map, prefix + "JoinType", this.JoinType);
            this.SetParamArraySimple(map, prefix + "ProductList.", this.ProductList);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
            this.SetParamSimple(map, prefix + "MemberId", this.MemberId);
            this.SetParamSimple(map, prefix + "IsShared", this.IsShared);
            this.SetParamSimple(map, prefix + "IsSelfBuy", this.IsSelfBuy);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "MigrationPhase", this.MigrationPhase);
        }
    }
}

