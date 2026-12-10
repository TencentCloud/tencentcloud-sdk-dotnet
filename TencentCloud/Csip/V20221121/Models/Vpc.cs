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

    public class Vpc : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 子网(只支持32位)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Subnet")]
        public ulong? Subnet{ get; set; }

        /// <summary>
        /// 互通vpc(只支持32位)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectedVpc")]
        public ulong? ConnectedVpc{ get; set; }

        /// <summary>
        /// 资产id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetId")]
        public string AssetId{ get; set; }

        /// <summary>
        /// region区域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 云服务器(只支持32位)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVM")]
        public ulong? CVM{ get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public Tag[] Tag{ get; set; }

        /// <summary>
        /// dns域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DNS")]
        public string[] DNS{ get; set; }

        /// <summary>
        /// 资产名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetName")]
        public string AssetName{ get; set; }

        /// <summary>
        /// cidr网段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CIDR")]
        public string CIDR{ get; set; }

        /// <summary>
        /// 资产创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nick")]
        public string Nick{ get; set; }

        /// <summary>
        /// 是否新资产 1新
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNewAsset")]
        public ulong? IsNewAsset{ get; set; }

        /// <summary>
        /// 是否核心资产1是 2不是
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCore")]
        public ulong? IsCore{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Subnet", this.Subnet);
            this.SetParamSimple(map, prefix + "ConnectedVpc", this.ConnectedVpc);
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "CVM", this.CVM);
            this.SetParamArrayObj(map, prefix + "Tag.", this.Tag);
            this.SetParamArraySimple(map, prefix + "DNS.", this.DNS);
            this.SetParamSimple(map, prefix + "AssetName", this.AssetName);
            this.SetParamSimple(map, prefix + "CIDR", this.CIDR);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Nick", this.Nick);
            this.SetParamSimple(map, prefix + "IsNewAsset", this.IsNewAsset);
            this.SetParamSimple(map, prefix + "IsCore", this.IsCore);
        }
    }
}

