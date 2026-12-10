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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class SubPackageBalance : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>独占额度。单位说明如下：</p><ul><li>套餐类型为专业套餐，单位取值为积分；</li><li>套餐类型为轻享套餐，单位取值为 token。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveQuota")]
        public string ExclusiveQuota{ get; set; }

        /// <summary>
        /// <p>独占额度已用量。单位说明如下：</p><ul><li>套餐类型为专业套餐，单位取值为积分；</li><li>套餐类型为轻享套餐，单位取值为 token。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveUsed")]
        public string ExclusiveUsed{ get; set; }

        /// <summary>
        /// <p>独占额度剩余量。单位说明如下：</p><ul><li>套餐类型为专业套餐，单位取值为积分；</li><li>套餐类型为轻享套餐，单位取值为 token。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveRemain")]
        public string ExclusiveRemain{ get; set; }

        /// <summary>
        /// <p>共享额度上限，-1 表示不限。单位说明如下：</p><ul><li>套餐类型为专业套餐，单位取值为积分；</li><li>套餐类型为轻享套餐，单位取值为 token。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedQuota")]
        public string SharedQuota{ get; set; }

        /// <summary>
        /// <p>共享额度已用量。单位说明如下：</p><ul><li>套餐类型为专业套餐，单位取值为积分；</li><li>套餐类型为轻享套餐，单位取值为 token。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedUsed")]
        public string SharedUsed{ get; set; }

        /// <summary>
        /// <p>共享额度剩余量。单位说明如下：</p><ul><li>套餐类型为专业套餐，单位取值为积分；</li><li>套餐类型为轻享套餐，单位取值为 token。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedRemain")]
        public string SharedRemain{ get; set; }

        /// <summary>
        /// <p>当前周期已用总量 exclusive_used + shared_used + overflow_used</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalUsed")]
        public string TotalUsed{ get; set; }

        /// <summary>
        /// <p>API Key 额度包状态。取值：0（正常）、1（耗尽）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ExclusiveQuota", this.ExclusiveQuota);
            this.SetParamSimple(map, prefix + "ExclusiveUsed", this.ExclusiveUsed);
            this.SetParamSimple(map, prefix + "ExclusiveRemain", this.ExclusiveRemain);
            this.SetParamSimple(map, prefix + "SharedQuota", this.SharedQuota);
            this.SetParamSimple(map, prefix + "SharedUsed", this.SharedUsed);
            this.SetParamSimple(map, prefix + "SharedRemain", this.SharedRemain);
            this.SetParamSimple(map, prefix + "TotalUsed", this.TotalUsed);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

