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

    public class AIGWConsumerGroupAIQuotaListResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>筛选后、分页前的规则总数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>分页配额明细，空结果为 []。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataList")]
        public AIGWQuotaRelationListItem[] DataList{ get; set; }

        /// <summary>
        /// <p>关系范围及 QuotaType / PeriodUnit 筛选后的告警统计，不受 AlarmLevels 或分页影响。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmStatistics")]
        public AIGWQuotaAlarmStatistics AlarmStatistics{ get; set; }

        /// <summary>
        /// <p>当前组织目录版本的不透明摘要，仅用于诊断，不是保存参数或并发锁。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationRevision")]
        public string OrganizationRevision{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamArrayObj(map, prefix + "DataList.", this.DataList);
            this.SetParamObj(map, prefix + "AlarmStatistics.", this.AlarmStatistics);
            this.SetParamSimple(map, prefix + "OrganizationRevision", this.OrganizationRevision);
        }
    }
}

