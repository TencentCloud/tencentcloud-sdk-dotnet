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

    public class IpAssetListVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资产id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetId")]
        public string AssetId{ get; set; }

        /// <summary>
        /// 资产name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetName")]
        public string AssetName{ get; set; }

        /// <summary>
        /// 资产类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// 地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 云防状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFWStatus")]
        public ulong? CFWStatus{ get; set; }

        /// <summary>
        /// 资产创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCreateTime")]
        public string AssetCreateTime{ get; set; }

        /// <summary>
        /// 公网IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// 公网ip类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIpType")]
        public ulong? PublicIpType{ get; set; }

        /// <summary>
        /// vpc
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// vpc名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// 用户uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// 核心
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCore")]
        public ulong? IsCore{ get; set; }

        /// <summary>
        /// 云上
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCloud")]
        public ulong? IsCloud{ get; set; }

        /// <summary>
        /// 网络攻击
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attack")]
        public ulong? Attack{ get; set; }

        /// <summary>
        /// 网络访问
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Access")]
        public ulong? Access{ get; set; }

        /// <summary>
        /// 网络拦截
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Intercept")]
        public ulong? Intercept{ get; set; }

        /// <summary>
        /// 入向带宽
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InBandwidth")]
        public string InBandwidth{ get; set; }

        /// <summary>
        /// 出向带宽
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutBandwidth")]
        public string OutBandwidth{ get; set; }

        /// <summary>
        /// 入向流量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InFlow")]
        public string InFlow{ get; set; }

        /// <summary>
        /// 出向流量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutFlow")]
        public string OutFlow{ get; set; }

        /// <summary>
        /// 最近扫描时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanTime")]
        public string LastScanTime{ get; set; }

        /// <summary>
        /// 端口风险
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortRisk")]
        public ulong? PortRisk{ get; set; }

        /// <summary>
        /// 漏洞风险
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulnerabilityRisk")]
        public ulong? VulnerabilityRisk{ get; set; }

        /// <summary>
        /// 配置风险
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigurationRisk")]
        public ulong? ConfigurationRisk{ get; set; }

        /// <summary>
        /// 扫描任务
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanTask")]
        public ulong? ScanTask{ get; set; }

        /// <summary>
        /// 弱口令
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeakPassword")]
        public ulong? WeakPassword{ get; set; }

        /// <summary>
        /// 内容风险
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebContentRisk")]
        public ulong? WebContentRisk{ get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public Tag[] Tag{ get; set; }

        /// <summary>
        /// eip主键
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressId")]
        public string AddressId{ get; set; }

        /// <summary>
        /// MemberId信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string MemberId{ get; set; }

        /// <summary>
        /// 风险服务暴露
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskExposure")]
        public long? RiskExposure{ get; set; }

        /// <summary>
        /// 是否新资产 1新
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNewAsset")]
        public ulong? IsNewAsset{ get; set; }

        /// <summary>
        /// 资产认证状态，0-待认证，1-认证成功，2-认证中，3+-认证失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifyStatus")]
        public long? VerifyStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
            this.SetParamSimple(map, prefix + "AssetName", this.AssetName);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "CFWStatus", this.CFWStatus);
            this.SetParamSimple(map, prefix + "AssetCreateTime", this.AssetCreateTime);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "PublicIpType", this.PublicIpType);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "IsCore", this.IsCore);
            this.SetParamSimple(map, prefix + "IsCloud", this.IsCloud);
            this.SetParamSimple(map, prefix + "Attack", this.Attack);
            this.SetParamSimple(map, prefix + "Access", this.Access);
            this.SetParamSimple(map, prefix + "Intercept", this.Intercept);
            this.SetParamSimple(map, prefix + "InBandwidth", this.InBandwidth);
            this.SetParamSimple(map, prefix + "OutBandwidth", this.OutBandwidth);
            this.SetParamSimple(map, prefix + "InFlow", this.InFlow);
            this.SetParamSimple(map, prefix + "OutFlow", this.OutFlow);
            this.SetParamSimple(map, prefix + "LastScanTime", this.LastScanTime);
            this.SetParamSimple(map, prefix + "PortRisk", this.PortRisk);
            this.SetParamSimple(map, prefix + "VulnerabilityRisk", this.VulnerabilityRisk);
            this.SetParamSimple(map, prefix + "ConfigurationRisk", this.ConfigurationRisk);
            this.SetParamSimple(map, prefix + "ScanTask", this.ScanTask);
            this.SetParamSimple(map, prefix + "WeakPassword", this.WeakPassword);
            this.SetParamSimple(map, prefix + "WebContentRisk", this.WebContentRisk);
            this.SetParamArrayObj(map, prefix + "Tag.", this.Tag);
            this.SetParamSimple(map, prefix + "AddressId", this.AddressId);
            this.SetParamSimple(map, prefix + "MemberId", this.MemberId);
            this.SetParamSimple(map, prefix + "RiskExposure", this.RiskExposure);
            this.SetParamSimple(map, prefix + "IsNewAsset", this.IsNewAsset);
            this.SetParamSimple(map, prefix + "VerifyStatus", this.VerifyStatus);
        }
    }
}

