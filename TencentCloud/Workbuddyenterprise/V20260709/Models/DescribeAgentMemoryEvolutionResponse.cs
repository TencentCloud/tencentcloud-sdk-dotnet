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

namespace TencentCloud.Workbuddyenterprise.V20260709.Models
{
    using System.Collections.Generic;

    public class DescribeAgentMemoryEvolutionResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>进化记录 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvolutionId")]
        public string EvolutionId{ get; set; }

        /// <summary>
        /// <p>版本名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionName")]
        public string VersionName{ get; set; }

        /// <summary>
        /// <p>整体状态，取值同 MemoryEvolution.Status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>审核状态，取值同 MemoryEvolution.ReviewStatus；不适用时不返回</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReviewStatus")]
        public string ReviewStatus{ get; set; }

        /// <summary>
        /// <p>生效状态，取值同 MemoryEvolution.EffectStatus；不适用时不返回</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectStatus")]
        public string EffectStatus{ get; set; }

        /// <summary>
        /// <p>创建时间（RFC3339，UTC）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// <p>到期时间（RFC3339，UTC），估算值：创建时间 + 72 小时</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiredTime")]
        public string ExpiredTime{ get; set; }

        /// <summary>
        /// <p>还没选边的冲突组数（被单条驳回的变更不计）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnconfirmedConflictGroupCount")]
        public long? UnconfirmedConflictGroupCount{ get; set; }

        /// <summary>
        /// <p>被单条驳回的变更数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RejectedChangeCount")]
        public long? RejectedChangeCount{ get; set; }

        /// <summary>
        /// <p>变更总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>变更列表（分页后）；有冲突组的变更排在最前</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChangeSet")]
        public MemoryEvolutionChange[] ChangeSet{ get; set; }

        /// <summary>
        /// <p>为 true 表示变更暂时读取失败（只会出现在已结束的记录上），不能当作“这一轮没有变更”</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChangesUnavailable")]
        public bool? ChangesUnavailable{ get; set; }

        /// <summary>
        /// <p>审批历史，最近的在前；空为 []</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReviewHistorySet")]
        public MemoryEvolutionReview[] ReviewHistorySet{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EvolutionId", this.EvolutionId);
            this.SetParamSimple(map, prefix + "VersionName", this.VersionName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ReviewStatus", this.ReviewStatus);
            this.SetParamSimple(map, prefix + "EffectStatus", this.EffectStatus);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "ExpiredTime", this.ExpiredTime);
            this.SetParamSimple(map, prefix + "UnconfirmedConflictGroupCount", this.UnconfirmedConflictGroupCount);
            this.SetParamSimple(map, prefix + "RejectedChangeCount", this.RejectedChangeCount);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamArrayObj(map, prefix + "ChangeSet.", this.ChangeSet);
            this.SetParamSimple(map, prefix + "ChangesUnavailable", this.ChangesUnavailable);
            this.SetParamArrayObj(map, prefix + "ReviewHistorySet.", this.ReviewHistorySet);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

