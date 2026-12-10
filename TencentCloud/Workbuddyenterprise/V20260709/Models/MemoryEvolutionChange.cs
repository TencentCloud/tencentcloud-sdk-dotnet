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

    public class MemoryEvolutionChange : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>变更 ID，使用 kinfra 返回的 ID，只在所属进化记录下有效</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChangeId")]
        public string ChangeId{ get; set; }

        /// <summary>
        /// <p>变更操作：ADD / UPDATE / DELETE。UPDATE / DELETE 暂无目标条目 ID 与修改前正文</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operation")]
        public string Operation{ get; set; }

        /// <summary>
        /// <p>领域标识（平台 kebab-case 标识，中文展示名的映射待定）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>主题标识（平台 kebab-case 标识）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Topic")]
        public string Topic{ get; set; }

        /// <summary>
        /// <p>标题</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// <p>正文</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Body")]
        public string Body{ get; set; }

        /// <summary>
        /// <p>变更理由</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rationale")]
        public string Rationale{ get; set; }

        /// <summary>
        /// <p>支持这条变更的人数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportCount")]
        public long? SupportCount{ get; set; }

        /// <summary>
        /// <p>true 表示本条在本轮不发布</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rejected")]
        public bool? Rejected{ get; set; }

        /// <summary>
        /// <p>驳回原因，Rejected 为 true 时有值</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RejectReason")]
        public string RejectReason{ get; set; }

        /// <summary>
        /// <p>脱敏来源</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceSet")]
        public MemoryEvolutionSource[] SourceSet{ get; set; }

        /// <summary>
        /// <p>冲突组；一条变更可以有多个</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConflictGroupSet")]
        public MemoryEvolutionConflict[] ConflictGroupSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ChangeId", this.ChangeId);
            this.SetParamSimple(map, prefix + "Operation", this.Operation);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Topic", this.Topic);
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "Body", this.Body);
            this.SetParamSimple(map, prefix + "Rationale", this.Rationale);
            this.SetParamSimple(map, prefix + "SupportCount", this.SupportCount);
            this.SetParamSimple(map, prefix + "Rejected", this.Rejected);
            this.SetParamSimple(map, prefix + "RejectReason", this.RejectReason);
            this.SetParamArrayObj(map, prefix + "SourceSet.", this.SourceSet);
            this.SetParamArrayObj(map, prefix + "ConflictGroupSet.", this.ConflictGroupSet);
        }
    }
}

