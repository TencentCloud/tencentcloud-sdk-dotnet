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

    public class AIGWModelScope : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>范围类型</p><p>枚举值：</p><ul><li>ALL： 允许全部访问</li><li>ALLOWLIST： 允许访问的模型列表</li><li>MAG： 模型访问组</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScopeType")]
        public string ScopeType{ get; set; }

        /// <summary>
        /// <p>允许访问的模型列表，ScopeType=ALLOWLIST时设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowList")]
        public string[] AllowList{ get; set; }

        /// <summary>
        /// <p>模型访问组，ScopeType=MAG时设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MagRefs")]
        public string[] MagRefs{ get; set; }

        /// <summary>
        /// <p>允许访问的模型与供应商列表；设置后以该列表作为模型范围。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowedModels")]
        public AIGWAllowedModel[] AllowedModels{ get; set; }

        /// <summary>
        /// <p>ALL 或 MAG 范围的统一时间窗，与 ModelTimeWindows 互斥。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeWindow")]
        public AIGWTimeWindowConfig TimeWindow{ get; set; }

        /// <summary>
        /// <p>ALLOWLIST 范围内各模型与供应商组合的时间窗。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelTimeWindows")]
        public AIGWModelTimeWindow[] ModelTimeWindows{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScopeType", this.ScopeType);
            this.SetParamArraySimple(map, prefix + "AllowList.", this.AllowList);
            this.SetParamArraySimple(map, prefix + "MagRefs.", this.MagRefs);
            this.SetParamArrayObj(map, prefix + "AllowedModels.", this.AllowedModels);
            this.SetParamObj(map, prefix + "TimeWindow.", this.TimeWindow);
            this.SetParamArrayObj(map, prefix + "ModelTimeWindows.", this.ModelTimeWindows);
        }
    }
}

