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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class VulInfoList : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 漏洞包含的事件id串，多个用“,”分割
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ids")]
        public string Ids{ get; set; }

        /// <summary>
        /// 漏洞名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 0: 待处理 1:忽略  3:已修复  5:检测中 6:修复中  8:修复失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 漏洞id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulId")]
        public ulong? VulId{ get; set; }

        /// <summary>
        /// 漏洞披露事件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishTime")]
        public string PublishTime{ get; set; }

        /// <summary>
        /// 最后检测时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastTime")]
        public string LastTime{ get; set; }

        /// <summary>
        /// 影响主机数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostCount")]
        public ulong? HostCount{ get; set; }

        /// <summary>
        /// 漏洞等级 1:低 2:中 3:高 4:严重
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public ulong? Level{ get; set; }

        /// <summary>
        /// 废弃字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("From")]
        public ulong? From{ get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Descript")]
        public string Descript{ get; set; }

        /// <summary>
        /// 废弃字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishTimeWisteria")]
        public string PublishTimeWisteria{ get; set; }

        /// <summary>
        /// 废弃字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameWisteria")]
        public string NameWisteria{ get; set; }

        /// <summary>
        /// 废弃字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DescriptWisteria")]
        public string DescriptWisteria{ get; set; }

        /// <summary>
        /// 聚合后事件状态串
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusStr")]
        public string StatusStr{ get; set; }

        /// <summary>
        /// cve编号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CveId")]
        public string CveId{ get; set; }

        /// <summary>
        /// CVSS评分
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CvssScore")]
        public float? CvssScore{ get; set; }

        /// <summary>
        /// 漏洞标签 多个逗号分割
        /// 
        /// 存在EXP:EXP
        /// 在野攻击:KNOWN_EXPLOITED
        /// 本地利用:LOCAL
        /// 必修漏洞:NEED_FIX
        /// 远程利用:NETWORK
        /// 存在POC:POC
        /// 系统重启:RESTART
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public string Labels{ get; set; }

        /// <summary>
        /// 是否能自动修复且包含能自动修复的主机， 0=否  1=是
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixSwitch")]
        public ulong? FixSwitch{ get; set; }

        /// <summary>
        /// 最后扫描任务的id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public ulong? TaskId{ get; set; }

        /// <summary>
        /// 是否支持防御， 0:不支持 1:支持
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportDefense")]
        public ulong? IsSupportDefense{ get; set; }

        /// <summary>
        /// 已防御的攻击次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefenseAttackCount")]
        public ulong? DefenseAttackCount{ get; set; }

        /// <summary>
        /// 首次出现时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstAppearTime")]
        public string FirstAppearTime{ get; set; }

        /// <summary>
        /// 漏洞类别 1: web-cms漏洞 2:应用漏洞  4: Linux软件漏洞 5: Windows系统漏洞
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulCategory")]
        public ulong? VulCategory{ get; set; }

        /// <summary>
        /// 攻击热度级别
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackLevel")]
        public ulong? AttackLevel{ get; set; }

        /// <summary>
        /// 漏洞修复后是否需要重启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixNoNeedRestart")]
        public bool? FixNoNeedRestart{ get; set; }

        /// <summary>
        /// 检测方式0 - 版本比对, 1 - POC验证
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public ulong? Method{ get; set; }

        /// <summary>
        /// 漏洞是否支持修复 0不支持，1支持
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulFixSwitch")]
        public ulong? VulFixSwitch{ get; set; }

        /// <summary>
        /// 最近修复时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestFixTime")]
        public string LatestFixTime{ get; set; }

        /// <summary>
        /// 漏洞对应机器的应用防护开启数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RaspOpenNodeCount")]
        public long? RaspOpenNodeCount{ get; set; }

        /// <summary>
        /// 漏洞对应机器的应用防护关闭数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RaspClosedNodeCount")]
        public long? RaspClosedNodeCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Ids", this.Ids);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "VulId", this.VulId);
            this.SetParamSimple(map, prefix + "PublishTime", this.PublishTime);
            this.SetParamSimple(map, prefix + "LastTime", this.LastTime);
            this.SetParamSimple(map, prefix + "HostCount", this.HostCount);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "From", this.From);
            this.SetParamSimple(map, prefix + "Descript", this.Descript);
            this.SetParamSimple(map, prefix + "PublishTimeWisteria", this.PublishTimeWisteria);
            this.SetParamSimple(map, prefix + "NameWisteria", this.NameWisteria);
            this.SetParamSimple(map, prefix + "DescriptWisteria", this.DescriptWisteria);
            this.SetParamSimple(map, prefix + "StatusStr", this.StatusStr);
            this.SetParamSimple(map, prefix + "CveId", this.CveId);
            this.SetParamSimple(map, prefix + "CvssScore", this.CvssScore);
            this.SetParamSimple(map, prefix + "Labels", this.Labels);
            this.SetParamSimple(map, prefix + "FixSwitch", this.FixSwitch);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "IsSupportDefense", this.IsSupportDefense);
            this.SetParamSimple(map, prefix + "DefenseAttackCount", this.DefenseAttackCount);
            this.SetParamSimple(map, prefix + "FirstAppearTime", this.FirstAppearTime);
            this.SetParamSimple(map, prefix + "VulCategory", this.VulCategory);
            this.SetParamSimple(map, prefix + "AttackLevel", this.AttackLevel);
            this.SetParamSimple(map, prefix + "FixNoNeedRestart", this.FixNoNeedRestart);
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "VulFixSwitch", this.VulFixSwitch);
            this.SetParamSimple(map, prefix + "LatestFixTime", this.LatestFixTime);
            this.SetParamSimple(map, prefix + "RaspOpenNodeCount", this.RaspOpenNodeCount);
            this.SetParamSimple(map, prefix + "RaspClosedNodeCount", this.RaspClosedNodeCount);
        }
    }
}

