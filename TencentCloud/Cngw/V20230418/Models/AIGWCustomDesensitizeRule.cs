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

    public class AIGWCustomDesensitizeRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>规则名称，同一配置内唯一，最长 64</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>RE2 兼容的正则表达式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pattern")]
        public string Pattern{ get; set; }

        /// <summary>
        /// <p>日志场景为掩码格式，转发场景为占位符；最长 64</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaskFormat")]
        public string MaskFormat{ get; set; }

        /// <summary>
        /// <p>单条自定义规则是否启用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Pattern", this.Pattern);
            this.SetParamSimple(map, prefix + "MaskFormat", this.MaskFormat);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
        }
    }
}

