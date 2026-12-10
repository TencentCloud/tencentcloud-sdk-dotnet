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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class EdgeVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 连接ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EdgeId")]
        public string EdgeId{ get; set; }

        /// <summary>
        /// 来源节点ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceNodeId")]
        public string SourceNodeId{ get; set; }

        /// <summary>
        /// 来源handle
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceHandle")]
        public string SourceHandle{ get; set; }

        /// <summary>
        /// 目标节点ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetNodeId")]
        public string TargetNodeId{ get; set; }

        /// <summary>
        /// 目标handle
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetHandle")]
        public string TargetHandle{ get; set; }

        /// <summary>
        /// 关系列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EdgeRelationList")]
        public EdgeRelationVO[] EdgeRelationList{ get; set; }

        /// <summary>
        /// 连接类型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EdgeType")]
        public string EdgeType{ get; set; }

        /// <summary>
        /// join别名（YAML模型中joins[].name物化到edge的值；本体关系join_ref.name按此引用。非YAML创建或未命名时为空串）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JoinName")]
        public string JoinName{ get; set; }

        /// <summary>
        /// join描述（YAML模型中joins[].description物化到edge的值，可为空串）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JoinDescription")]
        public string JoinDescription{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EdgeId", this.EdgeId);
            this.SetParamSimple(map, prefix + "SourceNodeId", this.SourceNodeId);
            this.SetParamSimple(map, prefix + "SourceHandle", this.SourceHandle);
            this.SetParamSimple(map, prefix + "TargetNodeId", this.TargetNodeId);
            this.SetParamSimple(map, prefix + "TargetHandle", this.TargetHandle);
            this.SetParamArrayObj(map, prefix + "EdgeRelationList.", this.EdgeRelationList);
            this.SetParamSimple(map, prefix + "EdgeType", this.EdgeType);
            this.SetParamSimple(map, prefix + "JoinName", this.JoinName);
            this.SetParamSimple(map, prefix + "JoinDescription", this.JoinDescription);
        }
    }
}

