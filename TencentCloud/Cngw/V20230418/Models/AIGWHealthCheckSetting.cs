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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWHealthCheckSetting : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>健康检查类型</p><p>枚举值：</p><ul><li>MCP： 标准mcp</li><li>HTTP： http</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckType")]
        public string HealthCheckType{ get; set; }

        /// <summary>
        /// <p>检查间隔</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckIntervalSecond")]
        public ulong? HealthCheckIntervalSecond{ get; set; }

        /// <summary>
        /// <p>检查超时时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckTimeout")]
        public ulong? HealthCheckTimeout{ get; set; }

        /// <summary>
        /// <p>检查失败阈值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckFailThreshold")]
        public ulong? HealthCheckFailThreshold{ get; set; }

        /// <summary>
        /// <p>检查恢复阈值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckRecoverThreshold")]
        public ulong? HealthCheckRecoverThreshold{ get; set; }

        /// <summary>
        /// <p>检查路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckPath")]
        public string HealthCheckPath{ get; set; }

        /// <summary>
        /// <p>检查方法</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckMethod")]
        public string HealthCheckMethod{ get; set; }

        /// <summary>
        /// <p>健康检查自定义范围状态码，每项格式 ^\d{3}-\d{3}$；200 ≤ start ≤ end ≤ 599；最多 10 个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthyHttpStatusRanges")]
        public string[] HealthyHttpStatusRanges{ get; set; }

        /// <summary>
        /// <p>健康检查自定义状态码数组，200 ≤ code ≤ 599；最多 20 个；</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthyHttpStatuses")]
        public long?[] HealthyHttpStatuses{ get; set; }

        /// <summary>
        /// <p>状态码模式</p><p>枚举值：</p><ul><li>default： 内置默认判定（2xx），不接受非空集合</li><li>custom： 自定义集合，集合为空表示全部不命中。不传=沿用存量</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthyStatusMode")]
        public string HealthyStatusMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HealthCheckType", this.HealthCheckType);
            this.SetParamSimple(map, prefix + "HealthCheckIntervalSecond", this.HealthCheckIntervalSecond);
            this.SetParamSimple(map, prefix + "HealthCheckTimeout", this.HealthCheckTimeout);
            this.SetParamSimple(map, prefix + "HealthCheckFailThreshold", this.HealthCheckFailThreshold);
            this.SetParamSimple(map, prefix + "HealthCheckRecoverThreshold", this.HealthCheckRecoverThreshold);
            this.SetParamSimple(map, prefix + "HealthCheckPath", this.HealthCheckPath);
            this.SetParamSimple(map, prefix + "HealthCheckMethod", this.HealthCheckMethod);
            this.SetParamArraySimple(map, prefix + "HealthyHttpStatusRanges.", this.HealthyHttpStatusRanges);
            this.SetParamArraySimple(map, prefix + "HealthyHttpStatuses.", this.HealthyHttpStatuses);
            this.SetParamSimple(map, prefix + "HealthyStatusMode", this.HealthyStatusMode);
        }
    }
}

