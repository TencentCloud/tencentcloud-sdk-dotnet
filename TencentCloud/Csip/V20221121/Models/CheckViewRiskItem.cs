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

    public class CheckViewRiskItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>检查项规则ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskRuleId")]
        public string RiskRuleId{ get; set; }

        /// <summary>
        /// <p>风险名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskTitle")]
        public string RiskTitle{ get; set; }

        /// <summary>
        /// <p>检查类型</p><p>枚举值：</p><ul><li>network_security： 网络安全</li><li>data_security： 数据安全</li><li>account_security： 账号安全</li><li>basic_security： 基础安全</li><li>security_audit： 安全审计</li><li>config_security： 配置安全</li><li>auth_control： 鉴权管控</li><li>permission_control： 权限管控</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckType")]
        public string CheckType{ get; set; }

        /// <summary>
        /// <p>风险等级</p><p>枚举值：</p><ul><li>critical： 严重</li><li>high： 高</li><li>medium： 中</li><li>low： 低</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Severity")]
        public string Severity{ get; set; }

        /// <summary>
        /// <p>存在1个风险项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskDesc")]
        public string RiskDesc{ get; set; }

        /// <summary>
        /// <p>首次发现时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>风险更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>云厂商</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>风险状态</p><p>枚举值：</p><ul><li>0： 未修复</li><li>1： 已忽略</li><li>2： 已修复</li><li>3： 已标记处置</li><li>4： 无风险</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskStatus")]
        public ulong? RiskStatus{ get; set; }

        /// <summary>
        /// <p>受影响资产数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCount")]
        public ulong? AssetCount{ get; set; }

        /// <summary>
        /// <p>风险数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskCount")]
        public ulong? RiskCount{ get; set; }

        /// <summary>
        /// <p>资产类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// <p>事件类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventType")]
        public string EventType{ get; set; }

        /// <summary>
        /// <p>处置分类</p><p>枚举值：</p><ul><li>emergency： 紧急风险治理</li><li>expose： 边界管控</li><li>asset_weakness： 云资产加固</li><li>safety_protection： 安全防护提升</li><li>optimize： 深度优化</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Classify")]
        public string Classify{ get; set; }

        /// <summary>
        /// <p>cspm规范条款</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardTerms")]
        public StandardTerm[] StandardTerms{ get; set; }

        /// <summary>
        /// <p>资产类型图标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeIconURL")]
        public string AssetTypeIconURL{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RiskRuleId", this.RiskRuleId);
            this.SetParamSimple(map, prefix + "RiskTitle", this.RiskTitle);
            this.SetParamSimple(map, prefix + "CheckType", this.CheckType);
            this.SetParamSimple(map, prefix + "Severity", this.Severity);
            this.SetParamSimple(map, prefix + "RiskDesc", this.RiskDesc);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "RiskStatus", this.RiskStatus);
            this.SetParamSimple(map, prefix + "AssetCount", this.AssetCount);
            this.SetParamSimple(map, prefix + "RiskCount", this.RiskCount);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "EventType", this.EventType);
            this.SetParamSimple(map, prefix + "Classify", this.Classify);
            this.SetParamArrayObj(map, prefix + "StandardTerms.", this.StandardTerms);
            this.SetParamSimple(map, prefix + "AssetTypeIconURL", this.AssetTypeIconURL);
        }
    }
}

