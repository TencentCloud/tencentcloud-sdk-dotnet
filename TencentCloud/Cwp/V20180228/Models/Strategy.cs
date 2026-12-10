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

    public class Strategy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 策略名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyName")]
        public string StrategyName{ get; set; }

        /// <summary>
        /// 策略id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyId")]
        public ulong? StrategyId{ get; set; }

        /// <summary>
        /// 基线检测项总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleCount")]
        public ulong? RuleCount{ get; set; }

        /// <summary>
        /// 主机数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostCount")]
        public ulong? HostCount{ get; set; }

        /// <summary>
        /// 扫描周期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanCycle")]
        public ulong? ScanCycle{ get; set; }

        /// <summary>
        /// 扫描时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanAt")]
        public string ScanAt{ get; set; }

        /// <summary>
        /// 是否可用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public ulong? Enabled{ get; set; }

        /// <summary>
        /// 通过率
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassRate")]
        public ulong? PassRate{ get; set; }

        /// <summary>
        /// 基线id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryIds")]
        public string CategoryIds{ get; set; }

        /// <summary>
        /// 是否默认策略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public ulong? IsDefault{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StrategyName", this.StrategyName);
            this.SetParamSimple(map, prefix + "StrategyId", this.StrategyId);
            this.SetParamSimple(map, prefix + "RuleCount", this.RuleCount);
            this.SetParamSimple(map, prefix + "HostCount", this.HostCount);
            this.SetParamSimple(map, prefix + "ScanCycle", this.ScanCycle);
            this.SetParamSimple(map, prefix + "ScanAt", this.ScanAt);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "PassRate", this.PassRate);
            this.SetParamSimple(map, prefix + "CategoryIds", this.CategoryIds);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
        }
    }
}

