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

    public class DimensionSourceVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 绑定记录 ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 来源类型：0-数据表 1-逻辑视图
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceCategory")]
        public long? SourceCategory{ get; set; }

        /// <summary>
        /// 来源表信息（SourceCategory=0 时有值），含库名/表名/catalog
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public SourceVO Source{ get; set; }

        /// <summary>
        /// 逻辑视图 ID（SourceCategory=1 时有值）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicalViewId")]
        public string LogicalViewId{ get; set; }

        /// <summary>
        /// 逻辑视图名称（SourceCategory=1 时有值）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicalViewName")]
        public string LogicalViewName{ get; set; }

        /// <summary>
        /// 该来源下的维度字段名（各来源的列名可以不同）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColName")]
        public string ColName{ get; set; }

        /// <summary>
        /// 该来源下的字段类型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColType")]
        public string ColType{ get; set; }

        /// <summary>
        /// 该来源下的字段描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColDesc")]
        public string ColDesc{ get; set; }

        /// <summary>
        /// 该来源下的虚拟字段表达式；非空即虚拟字段；多来源限定同一目录，数据源/目录来源见顶层 DimensionVO 对应字段
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Expression")]
        public string Expression{ get; set; }

        /// <summary>
        /// 该来源下是否分区字段
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionCol")]
        public bool? PartitionCol{ get; set; }

        /// <summary>
        /// 是否主绑定：字典取值来源、旧协议单值字段（ColName、Source）的取值来源；SourceList 中恰有一条为 true
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryBinding")]
        public bool? PrimaryBinding{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "SourceCategory", this.SourceCategory);
            this.SetParamObj(map, prefix + "Source.", this.Source);
            this.SetParamSimple(map, prefix + "LogicalViewId", this.LogicalViewId);
            this.SetParamSimple(map, prefix + "LogicalViewName", this.LogicalViewName);
            this.SetParamSimple(map, prefix + "ColName", this.ColName);
            this.SetParamSimple(map, prefix + "ColType", this.ColType);
            this.SetParamSimple(map, prefix + "ColDesc", this.ColDesc);
            this.SetParamSimple(map, prefix + "Expression", this.Expression);
            this.SetParamSimple(map, prefix + "PartitionCol", this.PartitionCol);
            this.SetParamSimple(map, prefix + "PrimaryBinding", this.PrimaryBinding);
        }
    }
}

