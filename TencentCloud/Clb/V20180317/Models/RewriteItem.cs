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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class RewriteItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>源模型名（重写规则的 key）。</p><p>特殊值 <code>default</code> 表示兜底规则（命中所有未显式列出的源模型）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceModel")]
        public string SourceModel{ get; set; }

        /// <summary>
        /// <p>目标模型名（重写规则的 value）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetModel")]
        public string TargetModel{ get; set; }

        /// <summary>
        /// <p>模型输出模态。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Capability")]
        public string Capability{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceModel", this.SourceModel);
            this.SetParamSimple(map, prefix + "TargetModel", this.TargetModel);
            this.SetParamSimple(map, prefix + "Capability", this.Capability);
        }
    }
}

