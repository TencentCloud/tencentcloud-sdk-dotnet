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

    public class RaspAutoOpenProtectionConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>应用攻击防护 0:关闭 1:开启</p><p>枚举值：</p><ul><li>0： 关闭</li><li>1： 开启</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulDefEnable")]
        public ulong? VulDefEnable{ get; set; }

        /// <summary>
        /// <p>检测模式 0:标准 1:重保</p><p>枚举值：</p><ul><li>0： 标准</li><li>1： 重保</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulDefMode")]
        public ulong? VulDefMode{ get; set; }

        /// <summary>
        /// <p>拦截动作 0:仅告警 1:全量拦截 2:仅拦截标准模式告警</p><p>枚举值：</p><ul><li>0： 仅告警</li><li>1： 全量拦截</li><li>2： 仅拦截标准模式告警</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulDefAction")]
        public ulong? VulDefAction{ get; set; }

        /// <summary>
        /// <p>内存马扫描 0:关闭 1:开启</p><p>枚举值：</p><ul><li>0： 关闭</li><li>1： 开启</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemShellDefEnable")]
        public ulong? MemShellDefEnable{ get; set; }

        /// <summary>
        /// <p>更多防护 0:不注入会重启的进程 1:注入</p><p>枚举值：</p><ul><li>0： 不注入会重启的进程</li><li>1： 注入</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SafeInject")]
        public ulong? SafeInject{ get; set; }

        /// <summary>
        /// <p>CPU阈值百分比 可配区间50-95</p><p>取值范围：[50, 95]</p><p>默认值：90</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerformanceLimitCpu")]
        public ulong? PerformanceLimitCpu{ get; set; }

        /// <summary>
        /// <p>内存阈值百分比 可配区间50-95</p><p>取值范围：[50, 95]</p><p>默认值：90</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerformanceLimitMem")]
        public ulong? PerformanceLimitMem{ get; set; }

        /// <summary>
        /// <p>剩余内存阈值，单位MB，取值100-1024</p><p>取值范围：[100, 1024]</p><p>单位：MB</p><p>默认值：500</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerformanceLimitMemAmount")]
        public ulong? PerformanceLimitMemAmount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VulDefEnable", this.VulDefEnable);
            this.SetParamSimple(map, prefix + "VulDefMode", this.VulDefMode);
            this.SetParamSimple(map, prefix + "VulDefAction", this.VulDefAction);
            this.SetParamSimple(map, prefix + "MemShellDefEnable", this.MemShellDefEnable);
            this.SetParamSimple(map, prefix + "SafeInject", this.SafeInject);
            this.SetParamSimple(map, prefix + "PerformanceLimitCpu", this.PerformanceLimitCpu);
            this.SetParamSimple(map, prefix + "PerformanceLimitMem", this.PerformanceLimitMem);
            this.SetParamSimple(map, prefix + "PerformanceLimitMemAmount", this.PerformanceLimitMemAmount);
        }
    }
}

