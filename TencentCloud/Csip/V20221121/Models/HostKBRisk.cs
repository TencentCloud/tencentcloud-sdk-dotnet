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

    public class HostKBRisk : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>风险记录 ID（kb_risk.id）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskID")]
        public ulong? RiskID{ get; set; }

        /// <summary>
        /// <p>Windows KB 补丁详细信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KBDetail")]
        public KBDetail KBDetail{ get; set; }

        /// <summary>
        /// <p>受影响主机数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectHostCount")]
        public ulong? EffectHostCount{ get; set; }

        /// <summary>
        /// <p>最近扫描时间<br>参数格式：YYYY-MM-DD HH:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestScanTime")]
        public string LatestScanTime{ get; set; }

        /// <summary>
        /// <p>所属账号列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Account")]
        public AccountBriefInfo[] Account{ get; set; }

        /// <summary>
        /// <p>修复状态<br>枚举值：<br>PENDING：待修复<br>SCANNING：扫描中<br>FIXED：已修复<br>IGNORED：已加白<br>FIXING：修复中<br>FIX_FAILED：修复失败</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskStatus")]
        public string RiskStatus{ get; set; }

        /// <summary>
        /// <p>是否最新补丁</p><p>枚举值：</p><ul><li>true： 是</li><li>false： 否</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNew")]
        public bool? IsNew{ get; set; }

        /// <summary>
        /// <p>修复任务id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixTaskId")]
        public string FixTaskId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RiskID", this.RiskID);
            this.SetParamObj(map, prefix + "KBDetail.", this.KBDetail);
            this.SetParamSimple(map, prefix + "EffectHostCount", this.EffectHostCount);
            this.SetParamSimple(map, prefix + "LatestScanTime", this.LatestScanTime);
            this.SetParamArrayObj(map, prefix + "Account.", this.Account);
            this.SetParamSimple(map, prefix + "RiskStatus", this.RiskStatus);
            this.SetParamSimple(map, prefix + "IsNew", this.IsNew);
            this.SetParamSimple(map, prefix + "FixTaskId", this.FixTaskId);
        }
    }
}

