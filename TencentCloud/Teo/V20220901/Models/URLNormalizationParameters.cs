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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class URLNormalizationParameters : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否开启 URL 规范化。</p><p>枚举值：</p><ul><li>on： 开启 URL 规范化。</li><li>off： 关闭 URL 规范化。</li></ul><p>开启后，客户端请求到达边缘节点时按 RFC-3986 规范化；规则引擎、缓存刷新预热、安全防护等均基于规范化后的 URL。对客户端接入与回源请求双向生效。Token 鉴权计算仍使用规范化前的 URL。当 Switch 取值为 on 时，需要设置 URL 规范化的行为（是否开启反斜杠规范为正斜杠 ConvertBackslashesToForwardSlashes、是否开启合并连续正斜杠 CollapseConsecutiveSlashes、请求参数是否开启百分比编码 PercentEncodeRequestParams）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// <p>是否开启反斜杠规范为正斜杠。</p><p>枚举值：</p><ul><li>on： 开启反斜杠规范为正斜杠。</li><li>off： 不开启反斜杠规范为正斜杠。</li></ul><p>默认值：off</p><p>该字段属于 URL 规范化的行为，若您需要开启反斜杠规范为正斜杠，则需要打开 URL 规范化开关，即 Switch 取值为 on。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConvertBackslashesToForwardSlashes")]
        public string ConvertBackslashesToForwardSlashes{ get; set; }

        /// <summary>
        /// <p>是否开启合并连续正斜杠。</p><p>枚举值：</p><ul><li>on： 表示开启合并连续正斜杠。</li><li>off： 表示不开启合并连续正斜杠。</li></ul><p>默认值：off</p><p>该字段属于 URL 规范化的行为，若您需要开启合并连续正斜杠，则需要打开 URL 规范化开关，即 Switch 取值为 on。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CollapseConsecutiveSlashes")]
        public string CollapseConsecutiveSlashes{ get; set; }

        /// <summary>
        /// <p>请求参数是否开启百分比编码。</p><p>枚举值：</p><ul><li>on： 请求参数开启百分比编码。</li><li>off： 请求参数不开启百分比编码。</li></ul><p>默认值：off</p><p>该字段属于 URL 规范化的行为，若您需要请求参数开启百分比编码，则需要打开 URL 规范化开关，即 Switch 取值为 on。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PercentEncodeRequestParams")]
        public string PercentEncodeRequestParams{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "ConvertBackslashesToForwardSlashes", this.ConvertBackslashesToForwardSlashes);
            this.SetParamSimple(map, prefix + "CollapseConsecutiveSlashes", this.CollapseConsecutiveSlashes);
            this.SetParamSimple(map, prefix + "PercentEncodeRequestParams", this.PercentEncodeRequestParams);
        }
    }
}

