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

    public class PublicAssetInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>租户ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public ulong? AppID{ get; set; }

        /// <summary>
        /// <p>云厂商</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>云厂商名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderName")]
        public string ProviderName{ get; set; }

        /// <summary>
        /// <p>云账号ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAccountID")]
        public string CloudAccountID{ get; set; }

        /// <summary>
        /// <p>云账号名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAccountName")]
        public string CloudAccountName{ get; set; }

        /// <summary>
        /// <p>资产ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetID")]
        public string AssetID{ get; set; }

        /// <summary>
        /// <p>资产名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetName")]
        public string AssetName{ get; set; }

        /// <summary>
        /// <p>资产类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// <p>资产类型名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeName")]
        public string AssetTypeName{ get; set; }

        /// <summary>
        /// <p>资产标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public AssetTag[] Tags{ get; set; }

        /// <summary>
        /// <p>公网地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// <p>公网地址类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressType")]
        public string AddressType{ get; set; }

        /// <summary>
        /// <p>解析地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResolvedAddress")]
        public string[] ResolvedAddress{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>防护状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectStatus")]
        public ulong? ProtectStatus{ get; set; }

        /// <summary>
        /// <p>风险数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskCount")]
        public ulong? RiskCount{ get; set; }

        /// <summary>
        /// <p>告警数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmCount")]
        public ulong? AlarmCount{ get; set; }

        /// <summary>
        /// <p>实例创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>首次同步时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstSyncTime")]
        public string FirstSyncTime{ get; set; }

        /// <summary>
        /// <p>更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>严重风险总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalRiskCount")]
        public ulong? CriticalRiskCount{ get; set; }

        /// <summary>
        /// <p>高风险总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighRiskCount")]
        public ulong? HighRiskCount{ get; set; }

        /// <summary>
        /// <p>中风险总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediumRiskCount")]
        public ulong? MediumRiskCount{ get; set; }

        /// <summary>
        /// <p>低风险总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowRiskCount")]
        public ulong? LowRiskCount{ get; set; }

        /// <summary>
        /// <p>资产唯一ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetRID")]
        public string AssetRID{ get; set; }

        /// <summary>
        /// <p>云安全中心标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomTags")]
        public CustomTag[] CustomTags{ get; set; }

        /// <summary>
        /// <p>资产类型图标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeIconURL")]
        public string AssetTypeIconURL{ get; set; }

        /// <summary>
        /// <p>DNS验证状态</p><p>枚举值：</p><ul><li>0： 不适用</li><li>1： 验证成功</li><li>2： 验证失败</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DNSCheckStatus")]
        public ulong? DNSCheckStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "ProviderName", this.ProviderName);
            this.SetParamSimple(map, prefix + "CloudAccountID", this.CloudAccountID);
            this.SetParamSimple(map, prefix + "CloudAccountName", this.CloudAccountName);
            this.SetParamSimple(map, prefix + "AssetID", this.AssetID);
            this.SetParamSimple(map, prefix + "AssetName", this.AssetName);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "AssetTypeName", this.AssetTypeName);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "AddressType", this.AddressType);
            this.SetParamArraySimple(map, prefix + "ResolvedAddress.", this.ResolvedAddress);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "ProtectStatus", this.ProtectStatus);
            this.SetParamSimple(map, prefix + "RiskCount", this.RiskCount);
            this.SetParamSimple(map, prefix + "AlarmCount", this.AlarmCount);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "FirstSyncTime", this.FirstSyncTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "CriticalRiskCount", this.CriticalRiskCount);
            this.SetParamSimple(map, prefix + "HighRiskCount", this.HighRiskCount);
            this.SetParamSimple(map, prefix + "MediumRiskCount", this.MediumRiskCount);
            this.SetParamSimple(map, prefix + "LowRiskCount", this.LowRiskCount);
            this.SetParamSimple(map, prefix + "AssetRID", this.AssetRID);
            this.SetParamArrayObj(map, prefix + "CustomTags.", this.CustomTags);
            this.SetParamSimple(map, prefix + "AssetTypeIconURL", this.AssetTypeIconURL);
            this.SetParamSimple(map, prefix + "DNSCheckStatus", this.DNSCheckStatus);
        }
    }
}

