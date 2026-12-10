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

    public class MemoryImportStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>导入 ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImportId")]
        public string ImportId{ get; set; }

        /// <summary>
        /// <p>导入状态：RUNNING（处理中）/ SUCCEEDED（全部成功）/ PARTIAL_FAILED（部分段失败或未提交）/ FAILED（全部失败）/ NEEDS_REVIEW（待核对）。进入终态时概览已刷新（刷新重试用尽的情况除外）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>切分后的总段数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentCount")]
        public long? SegmentCount{ get; set; }

        /// <summary>
        /// <p>已提交给平台的段数；小于 SegmentCount 说明提交中途失败</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubmittedCount")]
        public long? SubmittedCount{ get; set; }

        /// <summary>
        /// <p>平台处理成功的段数。不等于写入的条目数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SucceededCount")]
        public long? SucceededCount{ get; set; }

        /// <summary>
        /// <p>平台处理失败的段数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedCount")]
        public long? FailedCount{ get; set; }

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
            this.SetParamSimple(map, prefix + "ImportId", this.ImportId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SegmentCount", this.SegmentCount);
            this.SetParamSimple(map, prefix + "SubmittedCount", this.SubmittedCount);
            this.SetParamSimple(map, prefix + "SucceededCount", this.SucceededCount);
            this.SetParamSimple(map, prefix + "FailedCount", this.FailedCount);
            this.SetParamObj(map, prefix + "Operator.", this.Operator);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "FinishedTime", this.FinishedTime);
        }
    }
}

