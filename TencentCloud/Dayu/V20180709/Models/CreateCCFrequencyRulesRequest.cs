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

namespace TencentCloud.Dayu.V20180709.Models
{
    using System.Collections.Generic;

    public class CreateCCFrequencyRulesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 大禹子产品代号（bgpip表示高防IP；net表示高防IP专业版）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Business")]
        public string Business{ get; set; }

        /// <summary>
        /// 资源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 7层转发规则ID（通过获取7层转发规则接口可以获取规则ID）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// 匹配规则，取值["include"(前缀匹配)，"equal"(完全匹配)]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// 统计周期，单位秒，取值[10, 30, 60]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public ulong? Period{ get; set; }

        /// <summary>
        /// 访问次数，取值[1-10000]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReqNumber")]
        public ulong? ReqNumber{ get; set; }

        /// <summary>
        /// 执行动作，取值["alg"（人机识别）, "drop"（拦截）]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Act")]
        public string Act{ get; set; }

        /// <summary>
        /// 执行时间，单位秒，取值[1-900]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExeDuration")]
        public ulong? ExeDuration{ get; set; }

        /// <summary>
        /// URI字符串，必须以/开头，例如/abc/a.php，长度不超过31；当URI=/时，匹配模式只能选择前缀匹配；
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uri")]
        public string Uri{ get; set; }

        /// <summary>
        /// User-Agent字符串，长度不超过80
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAgent")]
        public string UserAgent{ get; set; }

        /// <summary>
        /// Cookie字符串，长度不超过40
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cookie")]
        public string Cookie{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Business", this.Business);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamSimple(map, prefix + "ReqNumber", this.ReqNumber);
            this.SetParamSimple(map, prefix + "Act", this.Act);
            this.SetParamSimple(map, prefix + "ExeDuration", this.ExeDuration);
            this.SetParamSimple(map, prefix + "Uri", this.Uri);
            this.SetParamSimple(map, prefix + "UserAgent", this.UserAgent);
            this.SetParamSimple(map, prefix + "Cookie", this.Cookie);
        }
    }
}

