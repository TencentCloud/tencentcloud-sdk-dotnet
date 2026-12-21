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

    public class DescribeRiskLoginDetectConfigEDRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>海外IP登录开关：0-关 1-开</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverseasIPEnable")]
        public ulong? OverseasIPEnable{ get; set; }

        /// <summary>
        /// <p>海外IP登录告警等级：0高危，1提示，2中危，3低危</p><p>枚举值：</p><ul><li>0： 高危</li><li>1： 提示</li><li>2： 中危</li><li>3： 低危</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverseasIPLevel")]
        public ulong? OverseasIPLevel{ get; set; }

        /// <summary>
        /// <p>IP非常用登录地开关：0-关 1-开</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnusualAreaEnable")]
        public ulong? UnusualAreaEnable{ get; set; }

        /// <summary>
        /// <p>IP非常用登录地告警等级：0高危，1提示，2中危，3低危</p><p>枚举值：</p><ul><li>0： 高危</li><li>1： 提示</li><li>2： 中危</li><li>3： 低危</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnusualAreaLevel")]
        public ulong? UnusualAreaLevel{ get; set; }

        /// <summary>
        /// <p>非工作时间登录开关：0-关 1-开</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OffWorkTimeEnable")]
        public ulong? OffWorkTimeEnable{ get; set; }

        /// <summary>
        /// <p>非工作时间登录告警等级：0高危，1提示，2中危，3低危</p><p>枚举值：</p><ul><li>0： 高危</li><li>1： 提示</li><li>2： 中危</li><li>3： 低危</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OffWorkTimeLevel")]
        public ulong? OffWorkTimeLevel{ get; set; }

        /// <summary>
        /// <p>合法工作时段起，HH:MM（00:00-23:59）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkTimeStart")]
        public string WorkTimeStart{ get; set; }

        /// <summary>
        /// <p>合法工作时段止，HH:MM（00:00-23:59）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkTimeEnd")]
        public string WorkTimeEnd{ get; set; }

        /// <summary>
        /// <p>生效星期，逗号分隔1-7（1=周一），空串表示全部</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkDays")]
        public string WorkDays{ get; set; }

        /// <summary>
        /// <p>登录基线自动学习开关：0-关 1-开</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoLearnEnable")]
        public ulong? AutoLearnEnable{ get; set; }

        /// <summary>
        /// <p>生效资产范围：0-指定主机（Quuids或TagIds命中） 1-全部主机</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public ulong? Scope{ get; set; }

        /// <summary>
        /// <p>自选主机QUUID列表（Scope=0时有效）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuids")]
        public string[] Quuids{ get; set; }

        /// <summary>
        /// <p>剔除主机QUUID列表，优先级最高，对所有Scope生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeQuuids")]
        public string[] ExcludeQuuids{ get; set; }

        /// <summary>
        /// <p>安全中心标签ID列表（Scope=0时与Quuids为或关系）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIds")]
        public string[] TagIds{ get; set; }

        /// <summary>
        /// <p>true表示该租户无配置记录，本响应为按付费等级构造的默认配置（未落库）；false表示库中已保存的配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public bool? IsDefault{ get; set; }

        /// <summary>
        /// <p>最近修改时间（YYYY-MM-DD HH:MM:SS），IsDefault=true时为空串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OverseasIPEnable", this.OverseasIPEnable);
            this.SetParamSimple(map, prefix + "OverseasIPLevel", this.OverseasIPLevel);
            this.SetParamSimple(map, prefix + "UnusualAreaEnable", this.UnusualAreaEnable);
            this.SetParamSimple(map, prefix + "UnusualAreaLevel", this.UnusualAreaLevel);
            this.SetParamSimple(map, prefix + "OffWorkTimeEnable", this.OffWorkTimeEnable);
            this.SetParamSimple(map, prefix + "OffWorkTimeLevel", this.OffWorkTimeLevel);
            this.SetParamSimple(map, prefix + "WorkTimeStart", this.WorkTimeStart);
            this.SetParamSimple(map, prefix + "WorkTimeEnd", this.WorkTimeEnd);
            this.SetParamSimple(map, prefix + "WorkDays", this.WorkDays);
            this.SetParamSimple(map, prefix + "AutoLearnEnable", this.AutoLearnEnable);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamArraySimple(map, prefix + "Quuids.", this.Quuids);
            this.SetParamArraySimple(map, prefix + "ExcludeQuuids.", this.ExcludeQuuids);
            this.SetParamArraySimple(map, prefix + "TagIds.", this.TagIds);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

