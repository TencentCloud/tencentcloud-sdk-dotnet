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

namespace TencentCloud.Dsgc.V20190723.Models
{
    using System.Collections.Generic;

    public class SuggestRiskLevelMatrixItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 分类分级等级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveLevel")]
        public RiskMatrixLevel SensitiveLevel{ get; set; }

        /// <summary>
        /// 脆弱项等级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulnerabilityLevel")]
        public RiskMatrixLevel VulnerabilityLevel{ get; set; }

        /// <summary>
        /// 风险名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskName")]
        public string RiskName{ get; set; }

        /// <summary>
        /// 分数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskScore")]
        public float? RiskScore{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "SensitiveLevel.", this.SensitiveLevel);
            this.SetParamObj(map, prefix + "VulnerabilityLevel.", this.VulnerabilityLevel);
            this.SetParamSimple(map, prefix + "RiskName", this.RiskName);
            this.SetParamSimple(map, prefix + "RiskScore", this.RiskScore);
        }
    }
}

