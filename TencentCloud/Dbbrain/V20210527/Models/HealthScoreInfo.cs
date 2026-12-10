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

namespace TencentCloud.Dbbrain.V20210527.Models
{
    using System.Collections.Generic;

    public class HealthScoreInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 异常详情。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssueTypes")]
        public IssueTypeInfo[] IssueTypes{ get; set; }

        /// <summary>
        /// 异常事件总数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventsTotalCount")]
        public long? EventsTotalCount{ get; set; }

        /// <summary>
        /// 健康得分。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthScore")]
        public long? HealthScore{ get; set; }

        /// <summary>
        /// 健康等级, 如："HEALTH", "SUB_HEALTH", "RISK", "HIGH_RISK"。
        /// 其中：
        /// HEALTH - 健康
        /// SUB_HEALTH - 亚健康
        /// RISK - 危险
        /// HIGH_RISK - 高危
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthLevel")]
        public string HealthLevel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "IssueTypes.", this.IssueTypes);
            this.SetParamSimple(map, prefix + "EventsTotalCount", this.EventsTotalCount);
            this.SetParamSimple(map, prefix + "HealthScore", this.HealthScore);
            this.SetParamSimple(map, prefix + "HealthLevel", this.HealthLevel);
        }
    }
}

