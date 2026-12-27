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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class SampleRuleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>参与匹配的字段名。日志中不存在该字段时视为不命中，继续匹配下一条规则。</p><p>入参限制：长度小于128，且不能为空字符串</p><p>全文类日志固定填  <code>__CONTENT__</code> 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// <p>匹配正则。</p><p>入参限制：长度小于256，不能为空字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rule")]
        public string Rule{ get; set; }

        /// <summary>
        /// <p>命中本规则时的上报比例</p><p>取值范围：[0.01, 100]</p><p>最多两位小数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rate")]
        public float? Rate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Rule", this.Rule);
            this.SetParamSimple(map, prefix + "Rate", this.Rate);
        }
    }
}

