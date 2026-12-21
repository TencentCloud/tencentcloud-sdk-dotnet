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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class SkillContentSecResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>内容安全检测结论。</p><p>枚举值：</p><ul><li>0：未知（检测失败或超时）</li><li>1：命中违规</li><li>2：无违规</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultCode")]
        public long? ResultCode{ get; set; }

        /// <summary>
        /// <p>内容安全检测标签。</p><p>枚举值：</p><ul><li>1：社会</li><li>2：违法（含翻墙代理工具）</li><li>3：色情</li><li>4：其他违规</li><li>5：欺诈</li><li>6：广告</li><li>p：政治</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultLabel")]
        public string ResultLabel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResultCode", this.ResultCode);
            this.SetParamSimple(map, prefix + "ResultLabel", this.ResultLabel);
        }
    }
}

