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

    public class ExposesItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>云厂商</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>云账号名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAccountName")]
        public string CloudAccountName{ get; set; }

        /// <summary>
        /// <p>云账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAccountId")]
        public string CloudAccountId{ get; set; }

        /// <summary>
        /// <p>域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// <p>端口或者端口范围</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public string Port{ get; set; }

        /// <summary>
        /// <p>开放</p><p>枚举值：</p><ul><li>close： 无法访问</li><li>open： 完全开放</li><li>acl： 受限访问</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>风险类型</p><p>枚举值：</p><ul><li>high_risk_port： 高危端口</li><li>no_standard_port： 非标端口</li><li>no_waf_protection： 未接入WAF防护</li><li>other： 其他</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskType")]
        public string RiskType{ get; set; }

        /// <summary>
        /// <p>acl类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclType")]
        public string AclType{ get; set; }

        /// <summary>
        /// <p>acl列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclList")]
        public string AclList{ get; set; }

        /// <summary>
        /// <p>资产ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetId")]
        public string AssetId{ get; set; }

        /// <summary>
        /// <p>实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>资产类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// <p>端口服务数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortServiceCount")]
        public ulong? PortServiceCount{ get; set; }

        /// <summary>
        /// <p>高危端口数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighRiskPortServiceCount")]
        public ulong? HighRiskPortServiceCount{ get; set; }

        /// <summary>
        /// <p>web应用数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebAppCount")]
        public ulong? WebAppCount{ get; set; }

        /// <summary>
        /// <p>有风险web应用数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskWebAppCount")]
        public ulong? RiskWebAppCount{ get; set; }

        /// <summary>
        /// <p>弱口令数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeakPasswordCount")]
        public ulong? WeakPasswordCount{ get; set; }

        /// <summary>
        /// <p>漏洞数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulCount")]
        public ulong? VulCount{ get; set; }

        /// <summary>
        /// <p>首次发现时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>最近更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>实例类型名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeName")]
        public string AssetTypeName{ get; set; }

        /// <summary>
        /// <p>开放状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayStatus")]
        public string DisplayStatus{ get; set; }

        /// <summary>
        /// <p>端口状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayRiskType")]
        public string DisplayRiskType{ get; set; }

        /// <summary>
        /// <p>扫描任务状态</p><p>枚举值：</p><ul><li>running： 任务运行中</li><li>finish： 任务已完成</li><li>fail： 任务已失败</li><li>stop： 任务已停止</li><li>unknown： 未知</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanTaskStatus")]
        public string ScanTaskStatus{ get; set; }

        /// <summary>
        /// <p>uuid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// <p>是否进行过安全体检</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasScan")]
        public string HasScan{ get; set; }

        /// <summary>
        /// <p>租户ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>租户ID字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppIdStr")]
        public string AppIdStr{ get; set; }

        /// <summary>
        /// <p>记录ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExposureID")]
        public ulong? ExposureID{ get; set; }

        /// <summary>
        /// <p>端口开放数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortDetectCount")]
        public ulong? PortDetectCount{ get; set; }

        /// <summary>
        /// <p>端口开放结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortDetectResult")]
        public string PortDetectResult{ get; set; }

        /// <summary>
        /// <p>标签</p><p>枚举值：</p><ul><li>legit_business： 合理业务</li><li>to_governance： 需要治理</li><li>temporary_open： 临时开放</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public string Tag{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// <p>待治理风险数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToGovernedRiskCount")]
        public ulong? ToGovernedRiskCount{ get; set; }

        /// <summary>
        /// <p>待治理风险内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToGovernedRiskContent")]
        public string ToGovernedRiskContent{ get; set; }

        /// <summary>
        /// <p>资产类型图标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeIconURL")]
        public string AssetTypeIconURL{ get; set; }

        /// <summary>
        /// <p>资产类型3D图标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeIconSolidURL")]
        public string AssetTypeIconSolidURL{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "CloudAccountName", this.CloudAccountName);
            this.SetParamSimple(map, prefix + "CloudAccountId", this.CloudAccountId);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "RiskType", this.RiskType);
            this.SetParamSimple(map, prefix + "AclType", this.AclType);
            this.SetParamSimple(map, prefix + "AclList", this.AclList);
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "PortServiceCount", this.PortServiceCount);
            this.SetParamSimple(map, prefix + "HighRiskPortServiceCount", this.HighRiskPortServiceCount);
            this.SetParamSimple(map, prefix + "WebAppCount", this.WebAppCount);
            this.SetParamSimple(map, prefix + "RiskWebAppCount", this.RiskWebAppCount);
            this.SetParamSimple(map, prefix + "WeakPasswordCount", this.WeakPasswordCount);
            this.SetParamSimple(map, prefix + "VulCount", this.VulCount);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "AssetTypeName", this.AssetTypeName);
            this.SetParamSimple(map, prefix + "DisplayStatus", this.DisplayStatus);
            this.SetParamSimple(map, prefix + "DisplayRiskType", this.DisplayRiskType);
            this.SetParamSimple(map, prefix + "ScanTaskStatus", this.ScanTaskStatus);
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamSimple(map, prefix + "HasScan", this.HasScan);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "AppIdStr", this.AppIdStr);
            this.SetParamSimple(map, prefix + "ExposureID", this.ExposureID);
            this.SetParamSimple(map, prefix + "PortDetectCount", this.PortDetectCount);
            this.SetParamSimple(map, prefix + "PortDetectResult", this.PortDetectResult);
            this.SetParamSimple(map, prefix + "Tag", this.Tag);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "ToGovernedRiskCount", this.ToGovernedRiskCount);
            this.SetParamSimple(map, prefix + "ToGovernedRiskContent", this.ToGovernedRiskContent);
            this.SetParamSimple(map, prefix + "AssetTypeIconURL", this.AssetTypeIconURL);
            this.SetParamSimple(map, prefix + "AssetTypeIconSolidURL", this.AssetTypeIconSolidURL);
        }
    }
}

