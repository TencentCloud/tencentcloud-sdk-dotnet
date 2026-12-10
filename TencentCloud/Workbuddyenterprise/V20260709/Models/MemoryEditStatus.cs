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

    public class MemoryEditStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>对话修改状态：QUEUED（排队）/ RUNNING（处理中）/ SUCCEEDED（完成）/ NO_CHANGE（无需修改，合法结果而非失败）/ FAILED（失败）/ NEEDS_REVIEW（待核对）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>失败原因，仅 FAILED / NEEDS_REVIEW 返回：DREAM_UNAVAILABLE / RATE_LIMITED / TASK_FAILED / RECEIPT_EXPIRED / SUBMIT_INTERRUPTED</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureReason")]
        public string FailureReason{ get; set; }

        /// <summary>
        /// <p>写入的条目数，仅 SUCCEEDED / NO_CHANGE 返回；0 是合法值（字段缺失与 0 含义不同）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntriesWritten")]
        public long? EntriesWritten{ get; set; }

        /// <summary>
        /// <p>指令的前 100 个字符</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstructionDigest")]
        public string InstructionDigest{ get; set; }

        /// <summary>
        /// <p>操作人</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public MemberRef Operator{ get; set; }

        /// <summary>
        /// <p>创建时间（RFC3339，UTC）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// <p>结束时间（RFC3339，UTC），未结束不返回</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishedTime")]
        public string FinishedTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "FailureReason", this.FailureReason);
            this.SetParamSimple(map, prefix + "EntriesWritten", this.EntriesWritten);
            this.SetParamSimple(map, prefix + "InstructionDigest", this.InstructionDigest);
            this.SetParamObj(map, prefix + "Operator.", this.Operator);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "FinishedTime", this.FinishedTime);
        }
    }
}

