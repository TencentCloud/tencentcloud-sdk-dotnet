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

    public class SkillLinkSecResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>链接安全检测结论。</p><p>枚举值：</p><ul><li>0：未知（检测失败或超时）</li><li>1：命中违规</li><li>2：无违规</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultCode")]
        public long? ResultCode{ get; set; }

        /// <summary>
        /// <p>链接推广违规标签。</p><p>枚举值：</p><ul><li>1：钓鱼欺诈</li><li>2：信息欺诈</li><li>3：虚假广告</li><li>4：恶意程序</li><li>5：博彩赌博</li><li>6：色情内容</li><li>7：垃圾信息</li><li>8：非法内容</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultType")]
        public long? ResultType{ get; set; }

        /// <summary>
        /// <p>本次送检的链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResultCode", this.ResultCode);
            this.SetParamSimple(map, prefix + "ResultType", this.ResultType);
            this.SetParamSimple(map, prefix + "Url", this.Url);
        }
    }
}

