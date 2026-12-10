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
    using System.Collections.Generic;

    public class BruteAttackRuleList : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>爆破事件发生的时间范围，单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeRange")]
        public ulong? TimeRange{ get; set; }

        /// <summary>
        /// <p>爆破事件失败次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginFailTimes")]
        public ulong? LoginFailTimes{ get; set; }

        /// <summary>
        /// <p>规则是否为空，为空则填充默认规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>爆破事件发生的时间范围，单位：秒（默认规则）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeRangeDefault")]
        public ulong? TimeRangeDefault{ get; set; }

        /// <summary>
        /// <p>爆破事件失败次数（默认规则）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginFailTimesDefault")]
        public ulong? LoginFailTimesDefault{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TimeRange", this.TimeRange);
            this.SetParamSimple(map, prefix + "LoginFailTimes", this.LoginFailTimes);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "TimeRangeDefault", this.TimeRangeDefault);
            this.SetParamSimple(map, prefix + "LoginFailTimesDefault", this.LoginFailTimesDefault);
        }
    }
}

