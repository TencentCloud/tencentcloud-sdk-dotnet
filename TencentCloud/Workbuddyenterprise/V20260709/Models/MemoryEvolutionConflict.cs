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

    public class MemoryEvolutionConflict : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>冲突组 ID，只在所属进化记录下有效</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConflictGroupId")]
        public string ConflictGroupId{ get; set; }

        /// <summary>
        /// <p>冲突点</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Point")]
        public string Point{ get; set; }

        /// <summary>
        /// <p>冲突的各方</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SideSet")]
        public MemoryEvolutionSide[] SideSet{ get; set; }

        /// <summary>
        /// <p>默认候选：SIDE_N 或 REJECT</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultCandidate")]
        public string DefaultCandidate{ get; set; }

        /// <summary>
        /// <p>已选候选：SIDE_N，或 REJECT（整组驳回，不发布任何一方）；空串表示还没选</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChosenCandidate")]
        public string ChosenCandidate{ get; set; }

        /// <summary>
        /// <p>是否已确认。批准前所有未被驳回的变更下的冲突组都必须已确认</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confirmed")]
        public bool? Confirmed{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConflictGroupId", this.ConflictGroupId);
            this.SetParamSimple(map, prefix + "Point", this.Point);
            this.SetParamArrayObj(map, prefix + "SideSet.", this.SideSet);
            this.SetParamSimple(map, prefix + "DefaultCandidate", this.DefaultCandidate);
            this.SetParamSimple(map, prefix + "ChosenCandidate", this.ChosenCandidate);
            this.SetParamSimple(map, prefix + "Confirmed", this.Confirmed);
        }
    }
}

