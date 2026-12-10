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

    public class ModifyAgentMemoryEvolutionChangeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Agent 业务 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentId")]
        public string AgentId{ get; set; }

        /// <summary>
        /// Agent 版本 ID（十进制字符串，与 DescribeAgentVersionList 返回的一致）。必须属于该 Agent；记忆按版本隔离
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionId")]
        public string VersionId{ get; set; }

        /// <summary>
        /// 进化记录 ID（DescribeAgentMemoryEvolutionList / DescribeMemoryEvolutionReviewList 返回）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvolutionId")]
        public string EvolutionId{ get; set; }

        /// <summary>
        /// 变更 ID（DescribeAgentMemoryEvolution 返回的 ChangeSet[].ChangeId）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChangeId")]
        public string ChangeId{ get; set; }

        /// <summary>
        /// 新标题；未传不改；去除首尾空白后不能为空，最长 200 个字符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// 新正文；未传不改；不能为空，最长 10000 个字符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Body")]
        public string Body{ get; set; }

        /// <summary>
        /// true 驳回本条（本轮不发布）；false 取消驳回；未传不改
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rejected")]
        public bool? Rejected{ get; set; }

        /// <summary>
        /// 驳回原因，只在 Rejected=true 时使用，最长 512 个字符（超出截断）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RejectReason")]
        public string RejectReason{ get; set; }

        /// <summary>
        /// 给本条变更下的冲突组选边；同一冲突组不能重复
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConflictDecisionSet")]
        public MemoryConflictDecision[] ConflictDecisionSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AgentId", this.AgentId);
            this.SetParamSimple(map, prefix + "VersionId", this.VersionId);
            this.SetParamSimple(map, prefix + "EvolutionId", this.EvolutionId);
            this.SetParamSimple(map, prefix + "ChangeId", this.ChangeId);
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "Body", this.Body);
            this.SetParamSimple(map, prefix + "Rejected", this.Rejected);
            this.SetParamSimple(map, prefix + "RejectReason", this.RejectReason);
            this.SetParamArrayObj(map, prefix + "ConflictDecisionSet.", this.ConflictDecisionSet);
        }
    }
}

