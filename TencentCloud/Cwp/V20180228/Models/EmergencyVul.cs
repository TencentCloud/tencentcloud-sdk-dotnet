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

    public class EmergencyVul : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 漏洞id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulId")]
        public ulong? VulId{ get; set; }

        /// <summary>
        /// 漏洞级别
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public ulong? Level{ get; set; }

        /// <summary>
        /// 漏洞名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulName")]
        public string VulName{ get; set; }

        /// <summary>
        /// 发布日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishDate")]
        public string PublishDate{ get; set; }

        /// <summary>
        /// 漏洞分类
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public ulong? Category{ get; set; }

        /// <summary>
        /// 漏洞状态 0未检测 1有风险 ，2无风险 ，3 检查中展示progress
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 最后扫描时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanTime")]
        public string LastScanTime{ get; set; }

        /// <summary>
        /// 扫描进度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public ulong? Progress{ get; set; }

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
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public string Labels{ get; set; }

        /// <summary>
        /// 影响机器数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostCount")]
        public ulong? HostCount{ get; set; }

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
        /// 检测规则 0 - 版本比对, 1 - POC验证
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public ulong? Method{ get; set; }

        /// <summary>
        /// 攻击热度级别
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackLevel")]
        public ulong? AttackLevel{ get; set; }

        /// <summary>
        /// 是否有漏洞主机开启漏洞防御
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefenseState")]
        public bool? DefenseState{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VulId", this.VulId);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "VulName", this.VulName);
            this.SetParamSimple(map, prefix + "PublishDate", this.PublishDate);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "LastScanTime", this.LastScanTime);
            this.SetParamSimple(map, prefix + "Progress", this.Progress);
            this.SetParamSimple(map, prefix + "CveId", this.CveId);
            this.SetParamSimple(map, prefix + "CvssScore", this.CvssScore);
            this.SetParamSimple(map, prefix + "Labels", this.Labels);
            this.SetParamSimple(map, prefix + "HostCount", this.HostCount);
            this.SetParamSimple(map, prefix + "IsSupportDefense", this.IsSupportDefense);
            this.SetParamSimple(map, prefix + "DefenseAttackCount", this.DefenseAttackCount);
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "AttackLevel", this.AttackLevel);
            this.SetParamSimple(map, prefix + "DefenseState", this.DefenseState);
        }
    }
}

