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

    public class AlertInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 告警ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// 告警名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 告警来源
        /// CFW:云防火墙
        /// WAF:Web应用防火墙
        /// CWP:主机安全
        /// CSIP:云安全中心
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// 告警等级
        /// 1:提示
        /// 2:低危
        /// 3:中危
        /// 4:高危
        /// 5:严重
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public ulong? Level{ get; set; }

        /// <summary>
        /// 攻击者
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attacker")]
        public RoleInfo Attacker{ get; set; }

        /// <summary>
        /// 受害者
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Victim")]
        public RoleInfo Victim{ get; set; }

        /// <summary>
        /// 证据数据(例如攻击内容等，base64编码)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceData")]
        public string EvidenceData{ get; set; }

        /// <summary>
        /// 证据位置(例如协议端口)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidenceLocation")]
        public string EvidenceLocation{ get; set; }

        /// <summary>
        /// 证据路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvidencePath")]
        public string EvidencePath{ get; set; }

        /// <summary>
        /// 首次告警时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 最近告警时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 告警次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public ulong? Count{ get; set; }

        /// <summary>
        /// 紧急缓解建议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UrgentSuggestion")]
        public string UrgentSuggestion{ get; set; }

        /// <summary>
        /// 根治建议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemediationSuggestion")]
        public string RemediationSuggestion{ get; set; }

        /// <summary>
        /// 处理状态
        /// 0：未处置，1：已忽略，2：已处置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 告警处理类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessType")]
        public string ProcessType{ get; set; }

        /// <summary>
        /// 告警大类
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 告警小类
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubType")]
        public string SubType{ get; set; }

        /// <summary>
        /// 下拉字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraInfo")]
        public AlertExtraInfo ExtraInfo{ get; set; }

        /// <summary>
        /// 聚合字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// 告警日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }

        /// <summary>
        /// appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public string AppID{ get; set; }

        /// <summary>
        /// 账户名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// 账户ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// 行为
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public ulong? Action{ get; set; }

        /// <summary>
        /// 风险排查
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskInvestigation")]
        public string RiskInvestigation{ get; set; }

        /// <summary>
        /// 风险处置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskTreatment")]
        public string RiskTreatment{ get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public string LogType{ get; set; }

        /// <summary>
        /// 语句检索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogSearch")]
        public string LogSearch{ get; set; }

        /// <summary>
        /// 告警名称英文（临时支持中国站英文版）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameEn")]
        public string NameEn{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamObj(map, prefix + "Attacker.", this.Attacker);
            this.SetParamObj(map, prefix + "Victim.", this.Victim);
            this.SetParamSimple(map, prefix + "EvidenceData", this.EvidenceData);
            this.SetParamSimple(map, prefix + "EvidenceLocation", this.EvidenceLocation);
            this.SetParamSimple(map, prefix + "EvidencePath", this.EvidencePath);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "UrgentSuggestion", this.UrgentSuggestion);
            this.SetParamSimple(map, prefix + "RemediationSuggestion", this.RemediationSuggestion);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ProcessType", this.ProcessType);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "SubType", this.SubType);
            this.SetParamObj(map, prefix + "ExtraInfo.", this.ExtraInfo);
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Date", this.Date);
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "RiskInvestigation", this.RiskInvestigation);
            this.SetParamSimple(map, prefix + "RiskTreatment", this.RiskTreatment);
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "LogSearch", this.LogSearch);
            this.SetParamSimple(map, prefix + "NameEn", this.NameEn);
        }
    }
}

