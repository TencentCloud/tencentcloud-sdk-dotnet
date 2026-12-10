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

    public class AIGWCrossServiceFallbackConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>触发条件</p><p>枚举值：</p><ul><li>ServiceUnavailable： 服务不可用</li><li>ConnectionTimeout： 连接超时</li><li>RateLimited： 限流</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerConditions")]
        public string[] TriggerConditions{ get; set; }

        /// <summary>
        /// <p>fallback 服务链</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FallbackServiceChain")]
        public AIGWFallbackServiceItem[] FallbackServiceChain{ get; set; }

        /// <summary>
        /// <p>额度降级触发配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaFallbackTrigger")]
        public AIGWLLMQuotaFallbackTrigger QuotaFallbackTrigger{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "TriggerConditions.", this.TriggerConditions);
            this.SetParamArrayObj(map, prefix + "FallbackServiceChain.", this.FallbackServiceChain);
            this.SetParamObj(map, prefix + "QuotaFallbackTrigger.", this.QuotaFallbackTrigger);
        }
    }
}

