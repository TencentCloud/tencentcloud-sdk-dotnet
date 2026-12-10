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

    public class MemoryScopeSummary : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 调用者是否可见该级记忆。Agent 级仅创建人与管理员可见，其他人为 false 且不含任何内容
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Visible")]
        public bool? Visible{ get; set; }

        /// <summary>
        /// 平台已保存的概览，空串表示尚未生成或还没有记忆。只读已保存的，不触发重新生成，可能落后于最新写入
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Summary")]
        public string Summary{ get; set; }

        /// <summary>
        /// 概览的生成时间（RFC3339，UTC）；没有概览时不返回
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GeneratedTime")]
        public string GeneratedTime{ get; set; }

        /// <summary>
        /// 为 true 表示读取概览失败（平台暂时不可用），应提示稍后重试，不能当作“尚无概览”；最近一次修改 / 导入来自本地记录，不受影响
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SummaryUnavailable")]
        public bool? SummaryUnavailable{ get; set; }

        /// <summary>
        /// 最近一次对话修改；没修改过不返回
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestEdit")]
        public MemoryEditStatus LatestEdit{ get; set; }

        /// <summary>
        /// 最近一次导入；没导入过不返回
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestImport")]
        public MemoryImportStatus LatestImport{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Visible", this.Visible);
            this.SetParamSimple(map, prefix + "Summary", this.Summary);
            this.SetParamSimple(map, prefix + "GeneratedTime", this.GeneratedTime);
            this.SetParamSimple(map, prefix + "SummaryUnavailable", this.SummaryUnavailable);
            this.SetParamObj(map, prefix + "LatestEdit.", this.LatestEdit);
            this.SetParamObj(map, prefix + "LatestImport.", this.LatestImport);
        }
    }
}

