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

namespace TencentCloud.Csip.V20221121.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class RuleContentRaspAllow : AbstractModel
    {
        
        /// <summary>
        /// <p>加白方式</p><p>枚举值：</p><ul><li>0： 恶意特征加白</li><li>1： 请求URL加白</li><li>2： IP/URL阻断（暂不支持）</li></ul>
        /// </summary>
        [JsonProperty("FilterType")]
        public long? FilterType{ get; set; }

        /// <summary>
        /// <p>匹配模式</p><p>枚举值：</p><ul><li>0： 完全匹配</li><li>1： 前缀匹配</li><li>2： 后缀匹配</li><li>4： 任意匹配</li><li>5： 部分匹配</li><li>6： 正则匹配</li></ul>
        /// </summary>
        [JsonProperty("MatchMode")]
        public long? MatchMode{ get; set; }

        /// <summary>
        /// <p>匹配内容</p>
        /// </summary>
        [JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// <p>攻击类型id</p>
        /// </summary>
        [JsonProperty("AttackType")]
        public string AttackType{ get; set; }

        /// <summary>
        /// <p>来源 IP，IP/IP段，支持ipv4，多个用英文;隔开</p>
        /// </summary>
        [JsonProperty("IP")]
        public string IP{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FilterType", this.FilterType);
            this.SetParamSimple(map, prefix + "MatchMode", this.MatchMode);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "AttackType", this.AttackType);
            this.SetParamSimple(map, prefix + "IP", this.IP);
        }
    }
}

