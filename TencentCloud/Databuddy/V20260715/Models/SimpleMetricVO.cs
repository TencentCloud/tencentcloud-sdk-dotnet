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

    public class SimpleMetricVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 指标ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 指标英文名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 指标标签
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// 指标业务口径
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 指标技术口径
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CalculateDescription")]
        public string CalculateDescription{ get; set; }

        /// <summary>
        /// 指标备注
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Note")]
        public string Note{ get; set; }

        /// <summary>
        /// 指标等级: 0-未定义 1-T1 2-T2 3-T3
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricLevel")]
        public long? MetricLevel{ get; set; }

        /// <summary>
        /// 指标类型: 0-简单指标 1-派生指标 2-转化指标 3-比例指标 4-累积指标等
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// 技术负责人ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DevelopOwnerId")]
        public string DevelopOwnerId{ get; set; }

        /// <summary>
        /// 技术负责人名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DevelopOwnerName")]
        public string DevelopOwnerName{ get; set; }

        /// <summary>
        /// 业务负责人ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessOwnerId")]
        public string BusinessOwnerId{ get; set; }

        /// <summary>
        /// 业务负责人名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessOwnerName")]
        public string BusinessOwnerName{ get; set; }

        /// <summary>
        /// 元数据状态: 3-草稿 1-已发布 2-已下线
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataStatus")]
        public long? MetadataStatus{ get; set; }

        /// <summary>
        /// 指标首字母索引
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public string Index{ get; set; }

        /// <summary>
        /// 偏移窗口
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OffsetWindow")]
        public OffsetWindowVO OffsetWindow{ get; set; }

        /// <summary>
        /// 指标过滤条件
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public string Filter{ get; set; }

        /// <summary>
        /// 来源ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceId")]
        public string SourceId{ get; set; }

        /// <summary>
        /// 依赖指标SourceId列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedSourceIdList")]
        public string[] RelatedSourceIdList{ get; set; }

        /// <summary>
        /// <p>逻辑视图 ID（与 SourceId 二选一，SourceCategory=1 时有值）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicalViewId")]
        public string LogicalViewId{ get; set; }

        /// <summary>
        /// <p>来源类型：0-数据源表 1-逻辑视图</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceCategory")]
        public long? SourceCategory{ get; set; }

        /// <summary>
        /// <p>依赖的简单指标的 LogicalViewId 列表（仅衍生指标有值，与 RelatedSourceIdList 互补：衍生指标可同时依赖数据表指标和逻辑视图指标，前端需两个列表都读取才能拿到完整的依赖来源集合）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelatedLogicalViewIdList")]
        public string[] RelatedLogicalViewIdList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CalculateDescription", this.CalculateDescription);
            this.SetParamSimple(map, prefix + "Note", this.Note);
            this.SetParamSimple(map, prefix + "MetricLevel", this.MetricLevel);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "DevelopOwnerId", this.DevelopOwnerId);
            this.SetParamSimple(map, prefix + "DevelopOwnerName", this.DevelopOwnerName);
            this.SetParamSimple(map, prefix + "BusinessOwnerId", this.BusinessOwnerId);
            this.SetParamSimple(map, prefix + "BusinessOwnerName", this.BusinessOwnerName);
            this.SetParamSimple(map, prefix + "MetadataStatus", this.MetadataStatus);
            this.SetParamSimple(map, prefix + "Index", this.Index);
            this.SetParamObj(map, prefix + "OffsetWindow.", this.OffsetWindow);
            this.SetParamSimple(map, prefix + "Filter", this.Filter);
            this.SetParamSimple(map, prefix + "SourceId", this.SourceId);
            this.SetParamArraySimple(map, prefix + "RelatedSourceIdList.", this.RelatedSourceIdList);
            this.SetParamSimple(map, prefix + "LogicalViewId", this.LogicalViewId);
            this.SetParamSimple(map, prefix + "SourceCategory", this.SourceCategory);
            this.SetParamArraySimple(map, prefix + "RelatedLogicalViewIdList.", this.RelatedLogicalViewIdList);
        }
    }
}

